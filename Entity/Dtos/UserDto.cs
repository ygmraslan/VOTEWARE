using Core.Entities;

namespace Entities.Dtos
{
    public class UserDto : IDto
    {
        public int UserID { get; set; }
        public string UserName { get; set; } = "";
        public string Email { get; set; } = "";
    }
}
