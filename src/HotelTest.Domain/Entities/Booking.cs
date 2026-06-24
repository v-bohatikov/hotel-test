using HotelTest.Domain.Enums;

namespace HotelTest.Domain.Entities;

public sealed class Booking
{
    public long Id { get; set; }

    public long RoomId { get; set; }

    public Room Room { get; set; } = null!;

    public long RatePlanId { get; set; }

    public RatePlan RatePlan { get; set; } = null!;

    public DateOnly CheckIn { get; set; }

    public DateOnly CheckOut { get; set; }

    public int Adults { get; set; }

    public int[]? ChildrenAges { get; set; }

    public BookingStatus Status { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}