using GymMembershipSystemTest.Models;
using Microsoft.EntityFrameworkCore;

namespace GymMembershipSystemTest.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<PersonalTrainer> PersonalTrainers { get; set; }
        public DbSet<Location> Locations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //relationships, restrict so deleting something doesnt delete appointment history
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Member)
                .WithMany(m => m.Appointments)
                .HasForeignKey(a => a.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.PersonalTrainer)
                .WithMany(t => t.Appointments)
                .HasForeignKey(a => a.PersonalTrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Location)
                .WithMany(l => l.Appointments)
                .HasForeignKey(a => a.LocationId)
                .OnDelete(DeleteBehavior.Restrict);

            //save enums as text ("Active") instead of numbers (0)
            modelBuilder.Entity<Member>()
                .Property(m => m.MembershipType)
                .HasConversion<string>()
                .HasMaxLength(50);

            modelBuilder.Entity<Member>()
                .Property(m => m.Status)
                .HasConversion<string>()
                .HasMaxLength(50);

            modelBuilder.Entity<Appointment>()
                .Property(a => a.Status)
                .HasConversion<string>()
                .HasMaxLength(50);

            //check constraints
            modelBuilder.Entity<Member>().ToTable(t =>
            {
                t.HasCheckConstraint("CK_Member_Fee", "[Fee] BETWEEN 0 AND 1000");
                t.HasCheckConstraint("CK_Member_MembershipType", "[MembershipType] IN ('Student', 'Basic', 'Standard', 'Premium')");
                t.HasCheckConstraint("CK_Member_Status", "[Status] IN ('Active', 'Frozen', 'Cancelled')");
            });

            modelBuilder.Entity<PersonalTrainer>().ToTable(t =>
                t.HasCheckConstraint("CK_PersonalTrainer_SessionFee", "[SessionFee] BETWEEN 0 AND 1000"));

            modelBuilder.Entity<Appointment>().ToTable(t =>
                t.HasCheckConstraint("CK_Appointment_Status", "[Status] IN ('Scheduled', 'Completed', 'NoShow', 'Cancelled')"));

            modelBuilder.Entity<Location>()
                .HasIndex(l => new { l.BranchName, l.Room })
                .IsUnique();

            // data seeding
            SeedData.Seed(modelBuilder);
        }
    }
}
