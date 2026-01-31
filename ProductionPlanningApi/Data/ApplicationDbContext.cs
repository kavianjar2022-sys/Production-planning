using Microsoft.EntityFrameworkCore;
using ProductionPlanningApi.Models;

namespace ProductionPlanningApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ProductionForm> ProductionForms { get; set; }
        public DbSet<DailySchedule> DailySchedules { get; set; }
        public DbSet<EquipmentControlForm> EquipmentControlForms { get; set; }
        public DbSet<LineEquipment> LineEquipments { get; set; }
        public DbSet<PackagingEquipment> PackagingEquipments { get; set; }
        public DbSet<LineChangeAnnouncementForm> LineChangeAnnouncementForms { get; set; }
        public DbSet<LineChangeDetail> LineChangeDetails { get; set; }
        public DbSet<ProductionDeviationForm> ProductionDeviationForms { get; set; }
        public DbSet<ProductionDeviationDetail> ProductionDeviationDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // تنظیمات رابطه بین ProductionForm و DailySchedule
            modelBuilder.Entity<ProductionForm>()
                .HasMany(p => p.DailySchedules)
                .WithOne(d => d.ProductionForm)
                .HasForeignKey(d => d.ProductionFormId)
                .OnDelete(DeleteBehavior.Cascade);

            // ایندکس برای بهبود عملکرد جستجو
            modelBuilder.Entity<ProductionForm>()
                .HasIndex(p => p.CreatedDate);

            modelBuilder.Entity<DailySchedule>()
                .HasIndex(d => new { d.ProductionFormId, d.DayNumber });

            // تنظیمات رابطه بین EquipmentControlForm و LineEquipment
            modelBuilder.Entity<EquipmentControlForm>()
                .HasMany(e => e.LineEquipments)
                .WithOne(l => l.EquipmentControlForm)
                .HasForeignKey(l => l.EquipmentControlFormId)
                .OnDelete(DeleteBehavior.Cascade);

            // تنظیمات رابطه بین EquipmentControlForm و PackagingEquipment
            modelBuilder.Entity<EquipmentControlForm>()
                .HasMany(e => e.PackagingEquipments)
                .WithOne(p => p.EquipmentControlForm)
                .HasForeignKey(p => p.EquipmentControlFormId)
                .OnDelete(DeleteBehavior.Cascade);

            // ایندکس برای بهبود عملکرد جستجو
            modelBuilder.Entity<EquipmentControlForm>()
                .HasIndex(e => e.CreatedDate);

            modelBuilder.Entity<LineEquipment>()
                .HasIndex(l => new { l.EquipmentControlFormId, l.DisplayOrder });

            modelBuilder.Entity<PackagingEquipment>()
                .HasIndex(p => new { p.EquipmentControlFormId, p.DisplayOrder });

            // تنظیمات رابطه بین LineChangeAnnouncementForm و LineChangeDetail
            modelBuilder.Entity<LineChangeAnnouncementForm>()
                .HasMany(f => f.LineChangeDetails)
                .WithOne(d => d.LineChangeAnnouncementForm)
                .HasForeignKey(d => d.LineChangeAnnouncementFormId)
                .OnDelete(DeleteBehavior.Cascade);

            // ایندکس برای بهبود عملکرد جستجو
            modelBuilder.Entity<LineChangeAnnouncementForm>()
                .HasIndex(f => f.Number);

            

            modelBuilder.Entity<LineChangeDetail>()
                .HasIndex(d => new { d.LineChangeAnnouncementFormId, d.DisplayOrder });

            modelBuilder.Entity<LineChangeDetail>()
                .HasIndex(d => d.LineNumber);

            // تنظیمات رابطه بین ProductionDeviationForm و ProductionDeviationDetail
            modelBuilder.Entity<ProductionDeviationForm>()
                .HasMany(f => f.ProductionDeviationDetails)
                .WithOne(d => d.ProductionDeviationForm)
                .HasForeignKey(d => d.ProductionDeviationFormId)
                .OnDelete(DeleteBehavior.Cascade);

            // ایندکس برای بهبود عملکرد جستجو
            modelBuilder.Entity<ProductionDeviationForm>()
                .HasIndex(f => f.Number);

            modelBuilder.Entity<ProductionDeviationForm>()
                .HasIndex(f => f.FormDate);

            modelBuilder.Entity<ProductionDeviationDetail>()
                .HasIndex(d => new { d.ProductionDeviationFormId, d.DisplayOrder });

            modelBuilder.Entity<ProductionDeviationDetail>()
                .HasIndex(d => d.LineNumber);
        }
    }
}
