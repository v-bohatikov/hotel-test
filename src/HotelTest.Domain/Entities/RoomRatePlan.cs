namespace HotelTest.Domain.Entities;

public sealed class RoomRatePlan
{
    public long RoomId { get; set; }

    public Room Room { get; set; } = null!;

    public long RatePlanId { get; set; }

    public RatePlan RatePlan { get; set; } = null!;
}