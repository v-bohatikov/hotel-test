namespace HotelTest.Domain.Entities;

public sealed class Room
{
    public long Id { get; set; }

    public long HotelId { get; set; }

    public Hotel Hotel { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int MaxAdults { get; set; }

    public int MaxChildren { get; set; }

    public ICollection<RoomRatePlan> RoomRatePlans { get; set; } = [ ];

    public ICollection<Booking> Bookings { get; set; } = [ ];
}