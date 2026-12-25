using Core.DataAccess.EntitiyFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Context;
using Entities.Concrete;
using Entities.Dtos;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfEventDal : EfEntityRepositoryBase<Event, VoteWareContext>, IEventDal
    {
        public EfEventDal(VoteWareContext context) : base(context)
        {
        }

        public EventPageDto GetPage(string? search, int? ownerId, int page, int pageSize)
        {
            var now = DateTime.Now;
            var events = Context.Events.AsNoTracking();
            if (ownerId != null) events = events.Where(e => e.UserID == ownerId);
            if (!string.IsNullOrWhiteSpace(search)) events = events.Where(e => e.EventName.Contains(search.Trim()));

            var totalCount = events.Count();
            var pageCount = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
            page = Math.Clamp(page, 1, pageCount);

            return new EventPageDto
            {
                TotalCount = totalCount,
                Page = page,
                PageCount = pageCount,
                // Önce oylaması sürenler, içlerinde süresi en yakın olan
                Events = events
                    .OrderBy(e => e.Deadline <= now).ThenBy(e => e.Deadline).ThenBy(e => e.EventID)
                    .Skip((page - 1) * pageSize).Take(pageSize)
                    .Select(e => new EventListDto
                    {
                        EventID = e.EventID,
                        EventName = e.EventName,
                        Description = e.Description,
                        Owner = e.User.UserName,
                        Deadline = e.Deadline,
                        IsOpen = e.Deadline > now,
                        DateCount = e.Dates.Count,
                        VoterCount = e.Dates.SelectMany(d => d.Votes).Select(v => v.UserID).Distinct().Count()
                    }).ToList()
            };
        }

        public Event? GetWithVotes(int eventId)
        {
            return Context.Events.AsNoTracking()
                .Include(e => e.User)
                .Include(e => e.Dates.OrderBy(d => d.StartsAt)).ThenInclude(d => d.Votes).ThenInclude(v => v.User)
                .SingleOrDefault(e => e.EventID == eventId);
        }
    }
}
