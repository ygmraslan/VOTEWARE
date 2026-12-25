using Core.DataAccess.EntitiyFramework;
using Core.Entities.Concrete;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfUserDal : EfEntityRepositoryBase<User, VoteWareContext>, IUserDal
    {
        public EfUserDal(VoteWareContext context) : base(context)
        {
        }

        public List<OperationClaim> GetClaims(User user)
        {
            var result = from operationClaim in Context.OperationClaims
                         join userOperationClaim in Context.UserOperationClaims
                         on operationClaim.Id equals userOperationClaim.OperationClaimId
                         where userOperationClaim.UserId == user.UserID
                         select operationClaim;
            return result.AsNoTracking().ToList();
        }

        public void AddClaim(User user, string claimName)
        {
            var claim = Context.OperationClaims.SingleOrDefault(c => c.Name == claimName) ?? new OperationClaim { Name = claimName };
            Context.UserOperationClaims.Add(new UserOperationClaim { UserId = user.UserID, OperationClaim = claim });
            Context.SaveChanges();
        }

        // Kullanıcının etkinlikleri kendiliğinden silinir, başka etkinliklere verdiği oylar burada silinir
        public override void Delete(User entity)
        {
            using var transaction = Context.Database.BeginTransaction();
            Context.Votes.Where(v => v.UserID == entity.UserID).ExecuteDelete();
            base.Delete(entity);
            transaction.Commit();
        }
    }
}
