using Core.Entities;

namespace Entities.Dtos
{
    public class EventListDto : IDto
    {
        public int EventID { get; set; }
        public string EventName { get; set; } = "";
        public string Description { get; set; } = "";
        public string Owner { get; set; } = "";
        public DateTime Deadline { get; set; }
        public bool IsOpen { get; set; }
        public int DateCount { get; set; }
        public int VoterCount { get; set; }
    }

    public class EventPageDto : IDto
    {
        public List<EventListDto> Events { get; set; } = [];
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageCount { get; set; }
    }
}
