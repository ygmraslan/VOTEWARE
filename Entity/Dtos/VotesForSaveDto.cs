using System.ComponentModel.DataAnnotations;
using Core.Entities;
using Entities.Concrete;

namespace Entities.Dtos
{
    public class VotesForSaveDto : IDto
    {
        public int EventID { get; set; }

        [Required]
        public List<VoteItemDto> Votes { get; set; } = [];
    }

    public class VoteItemDto : IDto
    {
        public int DateID { get; set; }

        [EnumDataType(typeof(VoteChoice))]
        public VoteChoice Choice { get; set; }
    }
}
