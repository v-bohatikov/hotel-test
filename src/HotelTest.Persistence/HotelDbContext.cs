using HotelTest.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelTest.Persistence;

public sealed class HotelDbContext : DbContext
{
    public HotelDbContext(DbContextOptions<HotelDbContext> options)
        : base(options)
    {
    }

    public DbSet<Hotel> Hotels => Set<Hotel>();

    public DbSet<Room> Rooms => Set<Room>();

    public DbSet<RatePlan> RatePlans => Set<RatePlan>();

    public DbSet<RoomRatePlan> RoomRatePlans => Set<RoomRatePlan>();

    public DbSet<Booking> Bookings => Set<Booking>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HotelDbContext).Assembly);
    }
}