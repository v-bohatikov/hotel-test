using HotelTest.Domain.Enums;
using HotelTest.Domain.ValueObjects;

namespace HotelTest.Application.Availability.Dtos;

public sealed record CancellationPolicyDto(
    CancellationPolicyType Type,
    int? FreeCancellationInDays);

public sealed record MealPlanDto(
    MealPlanType Type,
    string Description);

public sealed record RatePlanOfferDto(
    long RatePlanId,
    string Name,
    Money TotalPrice,
    CancellationPolicyDto CancellationPolicy,
    MealPlanDto? MealPlan);

public sealed record RoomDto(
    long RoomId,
    string Name,
    IReadOnlyList<RatePlanOfferDto> RatePlanOffers);

public sealed record SearchAvailabilityResultDto(
    IReadOnlyList<RoomDto> Rooms);