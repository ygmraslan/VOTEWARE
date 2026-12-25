using Core.DataAccess;
using Entities.Concrete;

namespace DataAccess.Abstract
{
    public interface IVoteDal : IEntityRepository<Vote>
    {
        /// <summary>Kullanıcının bir etkinlikteki bütün yanıtlarını tek seferde kaydeder.</summary>
        void SaveAll(int userId, IReadOnlyDictionary<int, VoteChoice> choices);

        /// <summary>Kullanıcının bir etkinlikteki yanıtlarını siler ve silinen kayıt sayısını döndürür.</summary>
        int DeleteAll(int eventId, int userId);
    }
}
