using Infrastructure.Persistence.EFC.Configurations;
using Infrastructure.Persistence.EFC.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.EFC.Contexts;

//DataContext hantera databaskoppling och mapping-konfigurationer.
public sealed class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
    public DbSet<PlayerEntity> Players => Set<PlayerEntity>();
    public DbSet<SessionEntity> Sessions => Set<SessionEntity>();
    public DbSet<BookingEntity> Bookings => Set<BookingEntity>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new PlayerEntityConfiguration());
        modelBuilder.ApplyConfiguration(new SessionEntityConfiguration());
        modelBuilder.ApplyConfiguration(new BookingEntityConfiguration());
    }
}
