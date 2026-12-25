using Business.Abstract;
using Business.Contants;
using Core.Entities.Concrete;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Business.Concrete
{
    public class AuthManager : IAuthService
    {
        private readonly IUserDal _userDal;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthManager(IUserDal userDal, IPasswordHasher<User> passwordHasher)
        {
            _userDal = userDal;
            _passwordHasher = passwordHasher;
        }

        public IDataResult<User> Register(UserForRegisterDto dto)
        {
            var email = Normalize(dto.Email);
            if (_userDal.Get(u => u.Email == email) != null)
                return new ErrorDataResult<User>(Messages.EmailInUse);

            return new SuccessDataResult<User>(CreateUser(dto.UserName.Trim(), email, dto.Password), Messages.UserAdded);
        }

        public IDataResult<User> Login(UserForLoginDto dto)
        {
            var email = Normalize(dto.Email);
            var user = _userDal.Get(u => u.Email == email);

            // Örnek kişilerin şifresi yoktur. Kayıtlı olmayan adresler yanıt süresinden
            // anlaşılmasın diye bu durumda da aynı iş yapılır.
            if (user == null || user.PasswordHash == "")
            {
                _passwordHasher.HashPassword(new User(), dto.Password);
                return new ErrorDataResult<User>(Messages.LoginFailed);
            }

            return _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password) == PasswordVerificationResult.Failed
                ? new ErrorDataResult<User>(Messages.LoginFailed)
                : new SuccessDataResult<User>(user, Messages.LoginSucceeded);
        }

        public bool EnsureAdmin(string email, string password)
        {
            email = Normalize(email);
            if (_userDal.Get(u => u.Email == email) != null) return false;

            _userDal.AddClaim(CreateUser("Admin", email, password), OperationClaim.Admin);
            return true;
        }

        private User CreateUser(string userName, string email, string password)
        {
            var user = new User { UserName = userName, Email = email };
            user.PasswordHash = _passwordHasher.HashPassword(user, password);
            _userDal.Add(user);
            return user;
        }

        private static string Normalize(string email)
        {
            return email.Trim().ToLowerInvariant();
        }
    }
}
