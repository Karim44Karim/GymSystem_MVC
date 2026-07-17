using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Data.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Windows.Markup;

namespace GymManagement.DAL.Data.DBContexts
{
    public class GymDbContext:IdentityDbContext<ApplicationUser>
    {
        public GymDbContext(DbContextOptions<GymDbContext> options ):base(options)
        {
            
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=.;DataBase=GymManagementDb; Trusted_Connection=true;TrustServerCertificate=true");
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.Entity<ApplicationUser>(eb =>
            { 
                eb.Property(u => u.FirstName).HasColumnType("varchar").HasMaxLength(50);
                eb.Property(u => u.LastName).HasColumnType("varchar").HasMaxLength(50);
            });
        }
        public DbSet<Plan> Plans { get; set; }

        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Category> Categories{ get; set; }
        public DbSet<HealthRecord> HealthRecords{ get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Membership> Memberships{ get; set; }
        public DbSet<Session> Sessions{ get; set; }
        public DbSet<Trainer> Trainers { get; set; }

    }
}
