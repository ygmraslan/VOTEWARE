using Core.Utilities.Results;
using Entities.Dtos;

namespace Business.Abstract
{
    public interface IDateService
    {
        IResult Add(DateForAddDto dto, CurrentUser currentUser);
        IResult Delete(int dateId, CurrentUser currentUser);
    }
}
