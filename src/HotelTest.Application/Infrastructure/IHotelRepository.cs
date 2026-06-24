using HotelTest.Domain.Entities;

namespace HotelTest.Application.Infrastructure;

public interface IHotelRepository
{
    Task<Hotel?> GetHotelAsync(
        long hotelId,
        CancellationToken cancellationToken);

    Task<bool> RoomBelongsToHotelAsync(
        long hotelId,
        long roomId,
        CancellationToken cancellationToken);

    Task<bool> RatePlanAppliesToRoomAsync(
        long roomId,
        long ratePlanId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Room>> GetAvailableHotelRoomsWithRatePlans(
        long hotelId,
        DateOnly checkIn,
        DateOnly checkOut,
        int adultCount,
        int childrenCount,
        CancellationToken cancellationToken);
}