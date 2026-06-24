using HotelTest.Domain.Enums;
using HotelTest.Domain.ValueObjects;

namespace HotelTest.Host.Contracts.Responses;

public sealed record CancellationPolicy(
    CancellationPolicyType Type,
    int? FreeCancellationInDays);

public sealed record MealPlan(
    MealPlanType Type,
    string Description);

public sealed record RatePlanOffer(
    long RatePlanId,
    string Name,
    Money TotalPrice,
    CancellationPolicy CancellationPolicy,
    MealPlan? MealPlan);

public sealed record AvailableRoom(
    long RoomId,
    string Name,
    IReadOnlyList<RatePlanOffer> RatePlanOffers);

public sealed record SearchAvailabilityResponse(
    IReadOnlyList<AvailableRoom> Rooms);