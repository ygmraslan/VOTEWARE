using Business.Abstract;
using Business.Contants;
using Core.Entities.Concrete;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Dtos;

namespace Business.Concrete
{
    public class UserManager : IUserService
    {
        private readonly IUserDal _userDal;

        public UserManager(IUserDal userDal)
        {
            _userDal = userDal;
        }

        public IDataResult<UserDto> GetById(int userId)
        {
            var user = _userDal.Get(u => u.UserID == userId);
            return user == null
                ? new ErrorDataResult<UserDto>(Messages.UserNotFound, ErrorType.NotFound)
                : new SuccessDataResult<UserDto>(ToDto(user));
        }

        public IDataResult<List<UserDto>> GetList()
        {
            return new SuccessDataResult<List<UserDto>>(_userDal.GetList().Select(ToDto).ToList());
        }

        public List<OperationClaim> GetClaims(User user)
        {
            return _userDal.GetClaims(user);
        }

        public IResult Delete(int userId, CurrentUser currentUser)
        {
            if (!currentUser.IsAdmin) return new ErrorResult(Messages.NotAllowed, ErrorType.Forbidden);
            if (userId == currentUser.UserID) return new ErrorResult(Messages.UserCannotDeleteSelf);

            var user = _userDal.Get(u => u.UserID == userId);
            if (user == null) return new ErrorResult(Messages.UserNotFound, ErrorType.NotFound);

            _userDal.Delete(user);
            return new SuccessResult(Messages.UserDeleted);
        }

        // Şifre özeti hiçbir zaman dışarı verilmez
        private static UserDto ToDto(User user)
        {
            return new UserDto { UserID = user.UserID, UserName = user.UserName, Email = user.Email };
        }
    }
}
