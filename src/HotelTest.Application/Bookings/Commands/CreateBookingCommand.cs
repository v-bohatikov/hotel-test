using Mediator;

namespace HotelTest.Application.Bookings.Commands;

public sealed record CreateBookingCommand(
    long HotelId,
    long RoomId,
    long RatePlanId,
    DateOnly CheckIn,
    DateOnly CheckOut,
    int Adults,
    IReadOnlyList<int>? ChildrenAges) : IRequest<long>;