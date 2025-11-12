using Microsoft.EntityFrameworkCore;

namespace _111316118.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Bloodtest> Bloodtest { get; set; }
        public DbSet<Urinetest> Urinetest { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 定義 Bloodtest 和 Urinetest 的外鍵關係
            modelBuilder.Entity<Bloodtest>()
                .HasOne(b => b.Patient)
                .WithMany(p => p.Bloodtests)
                .HasForeignKey(b => b.PatientId);

            modelBuilder.Entity<Urinetest>()
                .HasOne(u => u.Patient)
                .WithMany(p => p.Urinetests)
                .HasForeignKey(u => u.PatientId);
        }
    }
}
