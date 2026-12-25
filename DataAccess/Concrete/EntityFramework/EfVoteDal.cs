using Core.DataAccess.EntitiyFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Context;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfVoteDal : EfEntityRepositoryBase<Vote, VoteWareContext>, IVoteDal
    {
        public EfVoteDal(VoteWareContext context) : base(context)
        {
        }

        public void SaveAll(int userId, IReadOnlyDictionary<int, VoteChoice> choices)
        {
            var dateIds = choices.Keys.ToList();
            var existing = Context.Votes.Where(v => v.UserID == userId && dateIds.Contains(v.DateID)).ToDictionary(v => v.DateID);

            foreach (var (dateId, choice) in choices)
            {
                if (existing.TryGetValue(dateId, out var vote)) vote.Choice = choice;
                else Context.Votes.Add(new Vote { DateID = dateId, UserID = userId, Choice = choice });
            }
            Context.SaveChanges();
        }

        public int DeleteAll(int eventId, int userId)
        {
            return Context.Votes.Where(v => v.Date.EventID == eventId && v.UserID == userId).ExecuteDelete();
        }
    }
}
