using Core.Entities;

namespace Entities.Concrete
{
    /// <summary>Bir etkinlik için önerilen tarihlerden biri.</summary>
    public class Date : IEntity
    {
        public int DateID { get; set; }
        public DateTime StartsAt { get; set; }

        public int EventID { get; set; }
        public Event Event { get; set; } = null!;

        public List<Vote> Votes { get; set; } = [];
    }
}
