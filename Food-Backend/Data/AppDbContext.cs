using Food_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Food_Backend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<FoodDonation> FoodDonations { get; set; }
        public DbSet<NGOProfile> NGOProfiles { get; set; }
        public DbSet<VolunteerAssignment> VolunteerAssignments { get; set; }
        public DbSet<ImpactMetric> ImpactMetrics { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();

            modelBuilder.Entity<NGOProfile>()
                .HasOne(x => x.User)
                .WithOne(x => x.NGOProfile)
                .HasForeignKey<NGOProfile>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FoodDonation>()
                .HasOne(x => x.Donor)
                .WithMany(x => x.DonorFoodDonations)
                .HasForeignKey(x => x.DonorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FoodDonation>()
                .HasOne(x => x.AcceptedNgo)
                .WithMany(x => x.AcceptedFoodDonations)
                .HasForeignKey(x => x.AcceptedNgoId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<FoodDonation>()
                .HasOne(x => x.AssignedVolunteer)
                .WithMany()
                .HasForeignKey(x => x.AssignedVolunteerId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<VolunteerAssignment>()
                .HasOne(x => x.FoodDonation)
                .WithOne(x => x.VolunteerAssignment)
                .HasForeignKey<VolunteerAssignment>(x => x.FoodDonationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<VolunteerAssignment>()
                .HasOne(x => x.Volunteer)
                .WithMany(x => x.VolunteerAssignments)
                .HasForeignKey(x => x.VolunteerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ImpactMetric>()
                .HasOne(x => x.FoodDonation)
                .WithOne(x => x.ImpactMetric)
                .HasForeignKey<ImpactMetric>(x => x.FoodDonationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Notification>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AuditLog>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<User>().Property(x => x.Role).HasConversion<string>();
            modelBuilder.Entity<FoodDonation>().Property(x => x.Status).HasConversion<string>();
            modelBuilder.Entity<FoodDonation>().Property(x => x.UrgencyLevel).HasConversion<string>();
        }
    }
}
