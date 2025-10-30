using Microsoft.EntityFrameworkCore;
using portal.Domain.Entities;
using PortalSystem.Models;

namespace Portal.Api.Data
{
    public class PortalDbContext : DbContext
    {
        public PortalDbContext(DbContextOptions<PortalDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; } = default!;
        public DbSet<RegistrationForm> RegistrationForms { get; set; } = default!;
        public DbSet<RegistrationLine> RegistrationLines { get; set; } = default!;
        public DbSet<Course> Courses { get; set; } = default!;
        public DbSet<ClassOffering> ClassOfferings { get; set; } = default!;
        public DbSet<TimeSlot> TimeSlots { get; set; } = default!;
        public DbSet<Lecturer> Lecturers { get; set; } = default!;
        public DbSet<RegistrationWindow> RegistrationWindows { get; set; } = default!;
        public DbSet<Admin> Admins { get; set; } = default!;
        public DbSet<Session> Sessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // make RegNum unique
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.RegNum)
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}
