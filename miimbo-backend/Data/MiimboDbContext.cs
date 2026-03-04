using Microsoft.EntityFrameworkCore;
using miimbo_backend.Models;

namespace miimbo_backend.Data;

public class MiimboDbContext : DbContext
{
    public MiimboDbContext(DbContextOptions<MiimboDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Currency> Currencies { get; set; }
    public DbSet<Bono> Bonos { get; set; }
    public DbSet<PropertyType> PropertyTypes { get; set; }
    public DbSet<PriceRangeBbp> PriceRangesBbp { get; set; }
    public DbSet<PriceRangeBfh> PriceRangesBfh { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Property> Properties { get; set; }
    public DbSet<PaymentPlan> PaymentPlans { get; set; }
    public DbSet<PaymentPlanPeriod> PaymentPlanPeriods { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.Property(u => u.Name).HasMaxLength(100);
            e.Property(u => u.Lastname).HasMaxLength(100);
            e.Property(u => u.Email).HasMaxLength(255);
            e.Property(u => u.Password).HasMaxLength(255);
        });

        modelBuilder.Entity<PaymentPlan>()
            .HasMany(p => p.PaymentPlanPeriods)
            .WithOne()
            .HasForeignKey(pp => pp.IdPaymentPlan)
            .HasPrincipalKey(p => p.Id);
    }
}
