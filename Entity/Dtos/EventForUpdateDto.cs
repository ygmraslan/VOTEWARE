using System.ComponentModel.DataAnnotations;
using Core.Entities;

namespace Entities.Dtos
{
    public class EventForUpdateDto : IDto
    {
        [Required, StringLength(150), Display(Name = "Event name")]
        public string EventName { get; set; } = "";

        [Required, StringLength(1000)]
        public string Description { get; set; } = "";

        [Required, Display(Name = "Voting ends")]
        public DateTime? Deadline { get; set; }
    }
}
