namespace HotelTest.Domain.Entities;

public sealed class Hotel
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public ICollection<Room> Rooms { get; set; } = [ ];
}