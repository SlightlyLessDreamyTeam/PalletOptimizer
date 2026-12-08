using Microsoft.EntityFrameworkCore;
using PackMan.Data;
using PackMan.Models;
using System.Reflection.Emit;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace PackMan.Data {
  public class PackManDbContext : IdentityDbContext<AppUser> {

    public PackManDbContext(DbContextOptions<PackManDbContext> options) : base(options) {

    }


    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Pallet> Pallets => Set<Pallet>();
    public DbSet<Element> Elements => Set<Element>();
    public DbSet<Settings> Settings => Set<Settings>();


    protected override void OnModelCreating(ModelBuilder modelBuilder) {
      base.OnModelCreating(modelBuilder);

      modelBuilder.Entity<Order>(entity =>
      {
        entity.HasKey(o => o.TransportOrderId);
        entity.HasMany(o => o.Elements)
              .WithOne(e => e.Order)
              .HasForeignKey(e => e.TransportOrderId);
        entity.HasOne(o => o.Settings)
              .WithOne(s => s.Order)
              .HasForeignKey<Order>(o => o.SettingsId).IsRequired();
        entity.Property(o => o.RefOrderId).IsRequired();
      });

      modelBuilder.Entity<Settings>()
        .HasKey(s => s.Id);

      // Begrænsninger på Element
      modelBuilder.Entity<Settings>(entity => {
        entity.Property(s => s.MaxPalletPlaces).IsRequired();
        entity.Property(s => s.RotateMaxKg).IsRequired();
        entity.Property(s => s.EndPlate).IsRequired();

      });

      modelBuilder.Entity<Element>()
        .HasKey(e => e.ElementId);

      // Begrænsninger på Element
      modelBuilder.Entity<Element>(entity => {
        entity.Property(e => e.ElementId).ValueGeneratedNever();

        entity.Property(e => e.Rotate).IsRequired();
        entity.Property(e => e.palletType).IsRequired();
        entity.Property(e => e.Length).IsRequired();
        entity.Property(e => e.Width).IsRequired();
        entity.Property(e => e.Height).IsRequired();
        entity.Property(e => e.Weight).IsRequired();
        entity.Property(e => e.Series).IsRequired().HasMaxLength(100);
        entity.Property(e => e.Brand).IsRequired().HasMaxLength(100);
      });

      modelBuilder.Entity<Pallet>()
        .HasKey(e => e.Id);

      // Begrænsninger på Pallet
      modelBuilder.Entity<Pallet>(entity => {
        entity.Property(p => p.Description).IsRequired().HasMaxLength(300);
        entity.Property(p => p.Length).IsRequired();
        entity.Property(p => p.Width).IsRequired();
        entity.Property(p => p.Height).IsRequired();
        entity.Property(p => p.palletType).IsRequired();
        entity.Property(p => p.Weight).IsRequired();
        entity.Property(p => p.MaxWeight).IsRequired();
        entity.Property(p => p.MaxHeight).IsRequired();
        entity.Property(p => p.Overhang).IsRequired();
        entity.Property(p => p.AirBetweenElements).IsRequired();
        entity.Property(p => p.IsActive).IsRequired();

      });


    }

  }
}
