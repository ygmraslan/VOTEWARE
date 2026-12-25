using Business.Abstract;
using Business.Concrete;
using Core.Entities.Concrete;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using Microsoft.AspNetCore.Identity;
using global::Autofac;

namespace Business.DependencyResolvers.Autofac
{
    public class AutofacBusinessModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<AuthManager>().As<IAuthService>();
            builder.RegisterInstance(new PasswordHasher<User>()).As<IPasswordHasher<User>>();

            builder.RegisterType<UserManager>().As<IUserService>();
            builder.RegisterType<EfUserDal>().As<IUserDal>();

            builder.RegisterType<EventManager>().As<IEventService>();
            builder.RegisterType<EfEventDal>().As<IEventDal>();

            builder.RegisterType<DateManager>().As<IDateService>();
            builder.RegisterType<EfDateDal>().As<IDateDal>();

            builder.RegisterType<VoteManager>().As<IVoteService>();
            builder.RegisterType<EfVoteDal>().As<IVoteDal>();
        }
    }
}
