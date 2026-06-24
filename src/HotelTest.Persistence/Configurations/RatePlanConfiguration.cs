using HotelTest.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelTest.Persistence.Configurations;

public sealed class RatePlanConfiguration : IEntityTypeConfiguration<RatePlan>
{
    public void Configure(EntityTypeBuilder<RatePlan> builder)
    {
        builder.ToTable("rate_plans");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .ValueGeneratedOnAdd();
        builder.Property(r => r.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.OwnsOne(r => r.PricePerNight, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("price_per_night_amount")
                .HasColumnType("decimal(18,2)");
            money.Property(m => m.Currency)
                .HasColumnName("price_per_night_currency");
        });
    }
}