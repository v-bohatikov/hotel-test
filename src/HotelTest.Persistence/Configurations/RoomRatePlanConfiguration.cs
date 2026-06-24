using HotelTest.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelTest.Persistence.Configurations;

public sealed class RoomRatePlanConfiguration : IEntityTypeConfiguration<RoomRatePlan>
{
    public void Configure(EntityTypeBuilder<RoomRatePlan> builder)
    {
        builder.ToTable("room_rate_plans");

        builder.HasKey(rrp => new { rrp.RoomId, rrp.RatePlanId });

        builder.HasOne(rrp => rrp.Room)
            .WithMany(r => r.RoomRatePlans)
            .HasForeignKey(rrp => rrp.RoomId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(rrp => rrp.RatePlan)
            .WithMany(rp => rp.RoomRatePlans)
            .HasForeignKey(rrp => rrp.RatePlanId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}