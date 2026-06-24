using HotelTest.Application.Infrastructure;
using HotelTest.Domain.Entities;
using HotelTest.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelTest.Persistence.Repositories;

public sealed class HotelRepository(HotelDbContext context)
    : IHotelRepository
{
    public async Task<Hotel?> GetHotelAsync(
        long hotelId,
        CancellationToken cancellationToken)
    {
        return await context.Hotels
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.Id == hotelId, cancellationToken);
    }

    public Task<bool> RoomBelongsToHotelAsync(
        long hotelId,
        long roomId,
        CancellationToken cancellationToken)
    {
        return context.Rooms
            .AsNoTracking()
            .AnyAsync(room =>
                    room.Id == roomId &&
                    room.HotelId == hotelId,
                cancellationToken);
    }

    public Task<bool> RatePlanAppliesToRoomAsync(
        long roomId,
        long ratePlanId,
        CancellationToken cancellationToken)
    {
        return context.RoomRatePlans
            .AsNoTracking()
            .AnyAsync(roomRatePlan =>
                    roomRatePlan.RoomId == roomId &&
                    roomRatePlan.RatePlanId == ratePlanId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Room>> GetAvailableHotelRoomsWithRatePlans(
        long hotelId,
        DateOnly checkIn,
        DateOnly checkOut,
        int adultCount,
        int childrenCount,
        CancellationToken cancellationToken)
    {
        var hotelRoomsWithConfirmedBookingsAndRatePlansQuery = context.Rooms
            .Where(room => room.HotelId == hotelId)
            .Include(room => room.Bookings)
            .Include(room => room.RoomRatePlans)
            .ThenInclude(roomRatePlan => roomRatePlan.RatePlan)
            .AsNoTracking();

        var availableRooms = await hotelRoomsWithConfirmedBookingsAndRatePlansQuery
            .Where(room =>
                room.MaxAdults >= adultCount &&
                room.MaxChildren >= childrenCount &&
                !room.Bookings.Any(booking =>
                    booking.Status == BookingStatus.Confirmed &&
                    booking.CheckOut > checkIn &&
                    booking.CheckIn < checkOut))
            .ToListAsync(cancellationToken);

        return availableRooms;
    }
}