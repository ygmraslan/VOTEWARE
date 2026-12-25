using System.ComponentModel.DataAnnotations;
using Core.Entities;

namespace Entities.Dtos
{
    public class DateForAddDto : IDto
    {
        public int EventID { get; set; }

        [Required, Display(Name = "Date")]
        public DateTime? StartsAt { get; set; }
    }
}
