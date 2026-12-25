using Core.DataAccess;
using Entities.Concrete;
using Entities.Dtos;

namespace DataAccess.Abstract
{
    public interface IEventDal : IEntityRepository<Event>
    {
        EventPageDto GetPage(string? search, int? ownerId, int page, int pageSize);

        /// <summary>Etkinliği sahibi, tarihleri ve oylarıyla birlikte getirir.</summary>
        Event? GetWithVotes(int eventId);
    }
}
