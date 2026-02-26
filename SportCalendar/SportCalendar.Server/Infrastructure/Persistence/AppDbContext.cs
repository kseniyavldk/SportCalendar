using Microsoft.EntityFrameworkCore;
using SportCalendar.Api.Domain.Entities;

namespace SportCalendar.Api.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Exercise> Exercises => Set<Exercise>();
        public DbSet<ActivityType> ActivityTypes => Set<ActivityType>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Exercise>()
                .Property(e => e.Date)
                .HasColumnType("date"); 

            modelBuilder.Entity<ActivityType>().HasData(
                new ActivityType { Id = 1, Name = "Running", Unit = "km" },
                new ActivityType { Id = 2, Name = "Cycling", Unit = "km" },
                new ActivityType { Id = 3, Name = "Yoga", Unit = "minutes" },
                new ActivityType { Id = 4, Name = "Plank", Unit = "seconds" },
                new ActivityType { Id = 5, Name = "PushUps", Unit = "reps" }
            );
        }
    }
}