using Core.Utilities.Results;
using Entities.Dtos;

namespace Business.Abstract
{
    public interface IVoteService
    {
        IResult Save(VotesForSaveDto dto, CurrentUser currentUser);
        IResult Delete(int eventId, CurrentUser currentUser);
    }
}
