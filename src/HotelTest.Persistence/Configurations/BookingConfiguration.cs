using HotelTest.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelTest.Persistence.Configurations;

public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("bookings");

        builder.HasKey(booking => booking.Id);

        builder.Property(booking => booking.Id)
            .ValueGeneratedOnAdd();
        builder.Property(booking => booking.CreatedAt)
            .HasColumnType("timestamptz");
        builder.Property(booking => booking.ChildrenAges)
            .HasColumnType("integer[]");

        builder.HasIndex(booking =>
            new { booking.RoomId, booking.Status, booking.CheckIn, booking.CheckOut });

        builder.HasOne(booking => booking.Room)
            .WithMany(room => room.Bookings)
            .HasForeignKey(booking => booking.RoomId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(booking => booking.RatePlan)
            .WithMany()
            .HasForeignKey(booking => booking.RatePlanId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}