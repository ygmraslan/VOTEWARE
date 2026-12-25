using Core.Entities.Concrete;
using Core.Utilities.Results;
using Entities.Dtos;

namespace Business.Abstract
{
    public interface IUserService
    {
        IDataResult<UserDto> GetById(int userId);
        IDataResult<List<UserDto>> GetList();
        List<OperationClaim> GetClaims(User user);
        IResult Delete(int userId, CurrentUser currentUser);
    }
}
