using Business.Abstract;
using Business.Contants;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Dtos;

namespace Business.Concrete
{
    public class VoteManager : IVoteService
    {
        private readonly IVoteDal _voteDal;
        private readonly IEventDal _eventDal;
        private readonly IDateDal _dateDal;

        public VoteManager(IVoteDal voteDal, IEventDal eventDal, IDateDal dateDal)
        {
            _voteDal = voteDal;
            _eventDal = eventDal;
            _dateDal = dateDal;
        }

        public IResult Save(VotesForSaveDto dto, CurrentUser currentUser)
        {
            var error = CheckOpen(dto.EventID);
            if (error != null) return error;

            // Etkinliğin her tarihi için tam olarak bir yanıt gerekir
            var dateIds = _dateDal.GetList(d => d.EventID == dto.EventID).Select(d => d.DateID).Order();
            if (!dto.Votes.Select(v => v.DateID).Order().SequenceEqual(dateIds))
                return new ErrorResult(Messages.VoteIncomplete);

            _voteDal.SaveAll(currentUser.UserID, dto.Votes.ToDictionary(v => v.DateID, v => v.Choice));
            return new SuccessResult(Messages.VoteAdded);
        }

        public IResult Delete(int eventId, CurrentUser currentUser)
        {
            var error = CheckOpen(eventId);
            if (error != null) return error;

            return _voteDal.DeleteAll(eventId, currentUser.UserID) == 0
                ? new ErrorResult(Messages.VoteNotFound, ErrorType.NotFound)
                : new SuccessResult(Messages.VoteDeleted);
        }

        private IResult? CheckOpen(int eventId)
        {
            var @event = _eventDal.Get(e => e.EventID == eventId);
            if (@event == null) return new ErrorResult(Messages.EventNotFound, ErrorType.NotFound);
            return @event.Deadline <= DateTime.Now ? new ErrorResult(Messages.VotingClosed) : null;
        }
    }
}
