using Core.DataAccess.EntitiyFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework.Context;
using Entities.Concrete;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfDateDal : EfEntityRepositoryBase<Date, VoteWareContext>, IDateDal
    {
        public EfDateDal(VoteWareContext context) : base(context)
        {
        }
    }
}
