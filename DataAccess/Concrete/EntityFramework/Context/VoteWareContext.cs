using Core.Entities.Concrete;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework.Context
{
    public class VoteWareContext : DbContext
    {
        public VoteWareContext(DbContextOptions<VoteWareContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Date> Dates { get; set; }
        public DbSet<Vote> Votes { get; set; }
        public DbSet<OperationClaim> OperationClaims { get; set; }
        public DbSet<UserOperationClaim> UserOperationClaims { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<OperationClaim>().HasIndex(c => c.Name).IsUnique();
            modelBuilder.Entity<UserOperationClaim>().HasIndex(c => new { c.UserId, c.OperationClaimId }).IsUnique();
            modelBuilder.Entity<Date>().HasIndex(d => new { d.EventID, d.StartsAt }).IsUnique();

            // Bir kullanıcının bir tarih için tek oyu olabilir
            modelBuilder.Entity<Vote>().HasIndex(v => new { v.DateID, v.UserID }).IsUnique();

            // SQL Server iki ayrı yoldan silmeye izin vermez, kullanıcının oylarını EfUserDal siler
            modelBuilder.Entity<Vote>().HasOne(v => v.User).WithMany()
                .HasForeignKey(v => v.UserID).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
