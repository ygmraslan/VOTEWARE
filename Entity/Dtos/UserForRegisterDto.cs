using System.ComponentModel.DataAnnotations;
using Core.Entities;

namespace Entities.Dtos
{
    public class UserForRegisterDto : IDto
    {
        [Required, StringLength(50), Display(Name = "Name")]
        public string UserName { get; set; } = "";

        [Required, EmailAddress, StringLength(256)]
        public string Email { get; set; } = "";

        [Required, StringLength(128, MinimumLength = 10), DataType(DataType.Password)]
        public string Password { get; set; } = "";
    }
}
