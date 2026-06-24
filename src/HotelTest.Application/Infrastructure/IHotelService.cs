using HotelTest.Application.Availability.Dtos;
using HotelTest.Application.Availability.Queries;
using HotelTest.Application.Bookings.Commands;

namespace HotelTest.Application.Infrastructure;

public interface IHotelService
{
    Task<SearchAvailabilityResultDto> SearchAvailabilityAsync(
        SearchAvailabilityQuery query,
        CancellationToken cancellationToken);

    Task<long> CreateBookingAsync(
        CreateBookingCommand command,
        CancellationToken cancellationToken);
}