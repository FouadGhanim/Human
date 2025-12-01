using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Human.Models.Entities;

namespace Human.Models.Data
{
    public class HumanContext : IdentityDbContext<ApplicationUser>
    {
        public HumanContext(DbContextOptions<HumanContext> options) : base(options)
        {
        }

        public DbSet<Donor> Donors { get; set; }
        public DbSet<Volunteer> Volunteers { get; set; }
        public DbSet<VolunteerRequest> VolunteerRequests { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<MainProject> MainProjects { get; set; }
        public DbSet<SubProject> SubProjects { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // إعداد العلاقات والإعدادات الإضافية

            // العلاقة بين MainProject و SubProject
            modelBuilder.Entity<MainProject>()
                .HasMany(m => m.SubProjects)
                .WithOne(s => s.MainProject)
                .HasForeignKey(s => s.MainProjectId)
                .OnDelete(DeleteBehavior.Cascade);

          

            // إعدادات الفهرس للبحث السريع
            modelBuilder.Entity<Donor>()
                .HasIndex(d => d.PhoneNumber)
                .IsUnique(false);

            modelBuilder.Entity<Volunteer>()
                .HasIndex(v => v.MobileNumber)
                .IsUnique(false);

            modelBuilder.Entity<VolunteerRequest>()
                .HasIndex(vr => vr.Email)
                .IsUnique(false);

            modelBuilder.Entity<Contact>()
                .HasIndex(c => c.Email)
                .IsUnique(false);

            modelBuilder.Entity<MainProject>()
                .HasIndex(mp => mp.Name)
                .IsUnique(false);

            // إعدادات القيم الافتراضية
            modelBuilder.Entity<VolunteerRequest>()
                .Property(vr => vr.RequestDate)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Contact>()
                .Property(c => c.ContactDate)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Donor>()
                .Property(d => d.DonationDate)
                .HasDefaultValueSql("GETDATE()");

            // إعدادات أطوال الحقول إذا لزم الأمر
            modelBuilder.Entity<Donor>()
                .Property(d => d.DonationAmount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<MainProject>()
                .Property(mp => mp.SharePrice)
                .HasColumnType("decimal(18,2)");
        }
    }
}