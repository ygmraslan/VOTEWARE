using System.ComponentModel.DataAnnotations;
using Core.Entities;
using Core.Entities.Concrete;

namespace Entities.Concrete
{
    public class Event : IEntity
    {
        public int EventID { get; set; }

        [StringLength(150)]
        public string EventName { get; set; } = "";

        [StringLength(1000)]
        public string Description { get; set; } = "";

        /// <summary>Bu andan sonra oy verilemez.</summary>
        public DateTime Deadline { get; set; }

        public int UserID { get; set; }
        public User User { get; set; } = null!;

        public List<Date> Dates { get; set; } = [];
    }
}
