namespace HotelTest.Host.Contracts.Requests;

public sealed record CreateBookingRequest(
    long RatePlanId,
    DateOnly CheckIn,
    DateOnly CheckOut,
    int Adults,
    int[]? ChildrenAges);