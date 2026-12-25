using Business.Abstract;
using Business.Contants;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete;
using Entities.Dtos;

namespace Business.Concrete
{
    public class DateManager : IDateService
    {
        private readonly IDateDal _dateDal;
        private readonly IEventDal _eventDal;

        public DateManager(IDateDal dateDal, IEventDal eventDal)
        {
            _dateDal = dateDal;
            _eventDal = eventDal;
        }

        public IResult Add(DateForAddDto dto, CurrentUser currentUser)
        {
            var (@event, error) = GetOpenEvent(dto.EventID, currentUser);
            if (@event == null) return error!;

            var startsAt = EventRules.ToLocal(dto.StartsAt!.Value);
            var dates = _dateDal.GetList(d => d.EventID == dto.EventID).Select(d => d.StartsAt).Append(startsAt).ToList();
            var broken = EventRules.Check(@event.Deadline, dates);
            if (broken != null) return new ErrorResult(broken);

            _dateDal.Add(new Date { EventID = dto.EventID, StartsAt = startsAt });
            return new SuccessResult(Messages.DateAdded);
        }

        public IResult Delete(int dateId, CurrentUser currentUser)
        {
            var date = _dateDal.Get(d => d.DateID == dateId);
            if (date == null) return new ErrorResult(Messages.DateNotFound, ErrorType.NotFound);

            var (@event, error) = GetOpenEvent(date.EventID, currentUser);
            if (@event == null) return error!;

            if (_dateDal.GetList(d => d.EventID == date.EventID).Count <= EventRules.MinimumDates)
                return new ErrorResult(Messages.DateCount);

            _dateDal.Delete(date);
            return new SuccessResult(Messages.DateDeleted);
        }

        private (Event? Event, IResult? Error) GetOpenEvent(int eventId, CurrentUser currentUser)
        {
            var @event = _eventDal.Get(e => e.EventID == eventId);
            if (@event == null) return (null, new ErrorResult(Messages.EventNotFound, ErrorType.NotFound));
            if (!currentUser.CanManage(@event.UserID)) return (null, new ErrorResult(Messages.NotAllowed, ErrorType.Forbidden));
            if (@event.Deadline <= DateTime.Now) return (null, new ErrorResult(Messages.VotingClosed));
            return (@event, null);
        }
    }
}
