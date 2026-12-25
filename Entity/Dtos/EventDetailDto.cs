using Core.Entities;
using Entities.Concrete;

namespace Entities.Dtos
{
    public class EventDetailDto : IDto
    {
        public int EventID { get; set; }
        public string EventName { get; set; } = "";
        public string Description { get; set; } = "";
        public int OwnerID { get; set; }
        public string Owner { get; set; } = "";
        public DateTime Deadline { get; set; }
        public bool IsOpen { get; set; }
        public List<DateResultDto> Dates { get; set; } = [];

        /// <summary>Oy verenler. Giriş yapmamış ziyaretçilere gösterilmez.</summary>
        public List<VoterDto>? Voters { get; set; }
    }

    public class DateResultDto : IDto
    {
        public int DateID { get; set; }
        public DateTime StartsAt { get; set; }
        public int Yes { get; set; }
        public int Maybe { get; set; }
        public int No { get; set; }
        public bool IsBest { get; set; }
    }

    public class VoterDto : IDto
    {
        public int UserID { get; set; }
        public string UserName { get; set; } = "";

        /// <summary>Tarih numarasına göre verilen yanıtlar.</summary>
        public Dictionary<int, VoteChoice> Choices { get; set; } = [];
    }
}
