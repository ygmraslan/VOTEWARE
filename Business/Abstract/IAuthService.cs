using Core.Entities.Concrete;
using Core.Utilities.Results;
using Entities.Dtos;

namespace Business.Abstract
{
    public interface IAuthService
    {
        IDataResult<User> Register(UserForRegisterDto dto);
        IDataResult<User> Login(UserForLoginDto dto);

        /// <summary>Ayarlardaki yönetici hesabı yoksa oluşturur. Hesap yeni oluşturulduysa true döner.</summary>
        bool EnsureAdmin(string email, string password);
    }
}
