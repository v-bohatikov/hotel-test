using HotelTest.Application.Availability.Dtos;
using HotelTest.Application.Availability.Queries;
using HotelTest.Application.Infrastructure;
using Mediator;

namespace HotelTest.Application.Availability.Handlers;

public sealed class SearchAvailabilityQueryHandler(IHotelService hotelService)
    : IRequestHandler<SearchAvailabilityQuery, SearchAvailabilityResultDto>
{
    public async ValueTask<SearchAvailabilityResultDto> Handle(
        SearchAvailabilityQuery query,
        CancellationToken cancellationToken)
    {
        return await hotelService.SearchAvailabilityAsync(query, cancellationToken);
    }
}