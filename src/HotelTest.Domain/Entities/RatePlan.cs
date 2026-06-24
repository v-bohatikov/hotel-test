using HotelTest.Domain.Enums;
using HotelTest.Domain.ValueObjects;

namespace HotelTest.Domain.Entities;

public sealed class RatePlan
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public Money PricePerNight { get; set; } = null!;

    public CancellationPolicyType CancellationPolicyType { get; set; }

    public int? FreeCancellationInDays { get; set; }

    public MealPlanType? MealPlan { get; set; }

    public ICollection<RoomRatePlan> RoomRatePlans { get; set; } = [ ];
}