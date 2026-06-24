using HotelTest.Application.Availability.Dtos;
using HotelTest.Application.Availability.Queries;
using HotelTest.Application.Bookings.Commands;
using HotelTest.Host.Contracts.Requests;
using HotelTest.Host.Contracts.Responses;
using Mediator;

namespace HotelTest.Host.Endpoints;

public static class HotelEndpoints
{
    public static RouteGroupBuilder MapHotelEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/{hotelId:long}/availability/search", SearchAvailability)
            .WithName("SearchAvailability")
            .WithSummary("Search available rooms in a hotel")
            .WithDescription("Returns available rooms with applicable rate plans for the given dates and occupancy.")
            .Produces<SearchAvailabilityResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/{hotelId:long}/rooms/{roomId:long}/booking", CreateBooking)
            .WithName("CreateBooking")
            .WithSummary("Create a booking for a room")
            .WithDescription("Booking creation is not yet implemented.")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status501NotImplemented);

        return group;
    }

    private static async Task<IResult> SearchAvailability(
        long hotelId,
        SearchAvailabilityRequest request,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var query = new SearchAvailabilityQuery(
            hotelId,
            request.CheckIn,
            request.CheckOut,
            request.Adults,
            request.ChildrenAges);
        var result = await mediator.Send(query, cancellationToken);

        var response = MapResponse(result);
        return Results.Ok(response);
    }

    private static SearchAvailabilityResponse MapResponse(
        SearchAvailabilityResultDto availabilityResultDto)
    {
        var availableRooms = availabilityResultDto.Rooms
            .Select(MapRoom)
            .ToList();

        return new SearchAvailabilityResponse(availableRooms);
    }

    private static AvailableRoom MapRoom(RoomDto roomDto)
    {
        var offers = roomDto.RatePlanOffers
            .Select(offer => new RatePlanOffer(
                offer.RatePlanId,
                offer.Name,
                offer.TotalPrice,
                new CancellationPolicy(
                    offer.CancellationPolicy.Type,
                    offer.CancellationPolicy.FreeCancellationInDays),
                offer.MealPlan is not null
                    ? new MealPlan(offer.MealPlan.Type, offer.MealPlan.Description)
                    : null))
            .ToList();

        return new AvailableRoom(
            roomDto.RoomId,
            roomDto.Name,
            offers);
    }

    private static async Task<IResult> CreateBooking(
        long hotelId,
        long roomId,
        CreateBookingRequest request,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var command = new CreateBookingCommand(
            hotelId,
            roomId,
            request.RatePlanId,
            request.CheckIn,
            request.CheckOut,
            request.Adults,
            request.ChildrenAges);

        var result = await mediator.Send(command, cancellationToken);

        var response = new CreateBookingResponse(result);
        return Results.Ok(response);
    }
}