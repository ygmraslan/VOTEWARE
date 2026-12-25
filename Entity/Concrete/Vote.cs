using Core.Entities;
using Core.Entities.Concrete;

namespace Entities.Concrete
{
    /// <summary>Bir kullanıcının tek bir tarih için verdiği yanıt.</summary>
    public class Vote : IEntity
    {
        public int VoteID { get; set; }
        public VoteChoice Choice { get; set; }

        public int DateID { get; set; }
        public Date Date { get; set; } = null!;

        public int UserID { get; set; }
        public User User { get; set; } = null!;
    }
}
