using System.ComponentModel.DataAnnotations;

namespace Core.Entities.Concrete
{
    public class User : IEntity
    {
        public int UserID { get; set; }

        [StringLength(50)]
        public string UserName { get; set; } = "";

        [StringLength(256)]
        public string Email { get; set; } = "";

        public string PasswordHash { get; set; } = "";
    }
}
