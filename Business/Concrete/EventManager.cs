using Business.Abstract;
using Business.Contants;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete;
using Entities.Dtos;

namespace Business.Concrete
{
    public class EventManager : IEventService
    {
        private const int PageSize = 9;
        private readonly IEventDal _eventDal;
        private readonly IDateDal _dateDal;

        public EventManager(IEventDal eventDal, IDateDal dateDal)
        {
            _eventDal = eventDal;
            _dateDal = dateDal;
        }

        public IDataResult<EventPageDto> GetList(string? search, int? ownerId, int page)
        {
            return new SuccessDataResult<EventPageDto>(_eventDal.GetPage(search, ownerId, page, PageSize));
        }

        public IDataResult<EventDetailDto> GetById(int eventId, CurrentUser? currentUser)
        {
            var @event = _eventDal.GetWithVotes(eventId);
            if (@event == null) return new ErrorDataResult<EventDetailDto>(Messages.EventNotFound, ErrorType.NotFound);

            var detail = new EventDetailDto
            {
                EventID = @event.EventID,
                EventName = @event.EventName,
                Description = @event.Description,
                OwnerID = @event.UserID,
                Owner = @event.User.UserName,
                Deadline = @event.Deadline,
                IsOpen = @event.Deadline > DateTime.Now,
                Dates = @event.Dates.Select(d => new DateResultDto
                {
                    DateID = d.DateID,
                    StartsAt = d.StartsAt,
                    Yes = d.Votes.Count(v => v.Choice == VoteChoice.Yes),
                    Maybe = d.Votes.Count(v => v.Choice == VoteChoice.Maybe),
                    No = d.Votes.Count(v => v.Choice == VoteChoice.No)
                }).ToList()
            };
            MarkBest(detail.Dates);

            if (currentUser != null)
            {
                detail.Voters = @event.Dates.SelectMany(d => d.Votes).GroupBy(v => v.UserID)
                    .Select(votes => new VoterDto
                    {
                        UserID = votes.Key,
                        UserName = votes.First().User.UserName,
                        Choices = votes.ToDictionary(v => v.DateID, v => v.Choice)
                    })
                    .OrderBy(v => v.UserName).ToList();
            }
            return new SuccessDataResult<EventDetailDto>(detail);
        }

        public IDataResult<int> Add(EventForAddDto dto, CurrentUser currentUser)
        {
            var deadline = EventRules.ToLocal(dto.Deadline!.Value);
            var dates = dto.Dates.OfType<DateTime>().Select(EventRules.ToLocal).ToList();

            var error = EventRules.Check(deadline, dates);
            if (error != null) return new ErrorDataResult<int>(error);

            var @event = new Event
            {
                EventName = dto.EventName.Trim(),
                Description = dto.Description.Trim(),
                Deadline = deadline,
                UserID = currentUser.UserID,
                Dates = dates.Select(startsAt => new Date { StartsAt = startsAt }).ToList()
            };
            _eventDal.Add(@event);
            return new SuccessDataResult<int>(@event.EventID, Messages.EventAdded);
        }

        public IResult Update(int eventId, EventForUpdateDto dto, CurrentUser currentUser)
        {
            var @event = _eventDal.Get(e => e.EventID == eventId);
            if (@event == null) return new ErrorResult(Messages.EventNotFound, ErrorType.NotFound);
            if (!currentUser.CanManage(@event.UserID)) return new ErrorResult(Messages.NotAllowed, ErrorType.Forbidden);

            // Süresi dolmuş bir etkinliğin metni, süreye dokunmadan düzeltilebilir
            var deadline = EventRules.ToLocal(dto.Deadline!.Value);
            if (deadline != @event.Deadline)
            {
                var error = EventRules.Check(deadline, _dateDal.GetList(d => d.EventID == eventId).Select(d => d.StartsAt).ToList());
                if (error != null) return new ErrorResult(error);
            }

            @event.EventName = dto.EventName.Trim();
            @event.Description = dto.Description.Trim();
            @event.Deadline = deadline;
            _eventDal.Update(@event);
            return new SuccessResult(Messages.EventUpdated);
        }

        public IResult Delete(int eventId, CurrentUser currentUser)
        {
            var @event = _eventDal.Get(e => e.EventID == eventId);
            if (@event == null) return new ErrorResult(Messages.EventNotFound, ErrorType.NotFound);
            if (!currentUser.CanManage(@event.UserID)) return new ErrorResult(Messages.NotAllowed, ErrorType.Forbidden);

            _eventDal.Delete(@event);
            return new SuccessResult(Messages.EventDeleted);
        }

        // En çok "evet" alan tarih öne çıkar, eşitlikte "belki" sayısına bakılır
        private static void MarkBest(List<DateResultDto> dates)
        {
            var best = dates.Where(d => d.Yes + d.Maybe > 0).OrderByDescending(d => d.Yes).ThenByDescending(d => d.Maybe).FirstOrDefault();
            if (best == null) return;

            foreach (var date in dates) date.IsBest = date.Yes == best.Yes && date.Maybe == best.Maybe;
        }
    }
}
