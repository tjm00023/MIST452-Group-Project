using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SP24ClassGroup01;

namespace SP24MVCGroup01.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public DbSet<Address> Address { get; set; }
        public DbSet<AppAdmin> AppAdmin { get; set; }
        public DbSet<AppUser> AppUser { get; set; }
        public DbSet<Business> Business { get; set; }
        public DbSet<BusinessAdmin> BusinessAdmin { get; set; }
        public DbSet<BusinessSchedule> BusinessSchedule { get; set; }
        public DbSet<College> College { get; set; }
        public DbSet<CollegeAdmin> CollegeAdmin { get; set; }
        public DbSet<CollegeStudent> CollegeStudent { get; set; }
        public DbSet<Event> Event { get; set; }
        public DbSet<EventSchedule> EventSchedules { get; set; }
        public DbSet<Maintenance> Maintenance { get; set; }
        public DbSet<Menu> Menu { get; set; }
        public DbSet<PromoRedemption> PromoRedemption { get; set; }
        public DbSet<Promotion> Promotion { get; set; }
        public DbSet<Review> Review { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}
