using Microsoft.EntityFrameworkCore;
using PharmacyApp.Models;

namespace PharmacyApp.Data;

public class PharmacyDbContext : DbContext
{
    public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options)
        : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Medicine> Medicines => Set<Medicine>();
    public DbSet<SalesMaster> SalesMasters => Set<SalesMaster>();
    public DbSet<SalesDetail> SalesDetails => Set<SalesDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Medicine>()
            .HasIndex(m => new { m.MedicineName, m.BatchNo })
            .IsUnique();

        modelBuilder.Entity<SalesDetail>()
            .HasOne(sd => sd.SalesMaster)
            .WithMany(sm => sm.SalesDetails)
            .HasForeignKey(sd => sd.SalesMasterId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SalesDetail>()
            .HasOne(sd => sd.Medicine)
            .WithMany()
            .HasForeignKey(sd => sd.MedicineId);
    }
}
