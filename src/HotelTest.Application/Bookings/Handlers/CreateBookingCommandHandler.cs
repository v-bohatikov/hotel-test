using HotelTest.Application.Bookings.Commands;
using HotelTest.Application.Infrastructure;
using Mediator;

namespace HotelTest.Application.Bookings.Handlers;

public sealed class CreateBookingCommandHandler(IHotelService hotelService)
    : IRequestHandler<CreateBookingCommand, long>
{
    public async ValueTask<long> Handle(
        CreateBookingCommand command,
        CancellationToken cancellationToken)
    {
        return await hotelService.CreateBookingAsync(command, cancellationToken);
    }
}