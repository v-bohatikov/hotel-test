namespace HotelTest.Host.Contracts.Requests;

public sealed record SearchAvailabilityRequest(
    DateOnly CheckIn,
    DateOnly CheckOut,
    int Adults,
    int[]? ChildrenAges);