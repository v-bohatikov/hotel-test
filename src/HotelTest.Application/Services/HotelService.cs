using HotelTest.Application.Availability.Dtos;
using HotelTest.Application.Availability.Queries;
using HotelTest.Application.Bookings.Commands;
using HotelTest.Application.Infrastructure;
using HotelTest.Domain.Entities;
using HotelTest.Domain.Enums;
using HotelTest.Domain.Exceptions;
using HotelTest.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace HotelTest.Application.Services;

public sealed class HotelService(
    IHotelRepository repository,
    ILogger<HotelService> logger) : IHotelService
{
    private static readonly Dictionary<MealPlanType, string> MealDescriptions = new()
    {
        [MealPlanType.Breakfast] = "Breakfast included",
        [MealPlanType.HalfBoard] = "Half board included",
        [MealPlanType.FullBoard] = "Full board included",
        [MealPlanType.AllInclusive] = "All inclusive"
    };

    public async Task<long> CreateBookingAsync(
        CreateBookingCommand command,
        CancellationToken cancellationToken)
    {
        var hotel = await repository.GetHotelAsync(command.HotelId, cancellationToken);
        if (hotel is null)
        {
            var errorMessage = $"Hotel with id {command.HotelId} was not found.";
            throw new NotFoundException(errorMessage);
        }

        if (!await repository.RoomBelongsToHotelAsync(command.HotelId, command.RoomId, cancellationToken))
        {
            var errorMessage = $"Room with id {command.RoomId} was not found in hotel {command.HotelId}.";
            throw new NotFoundException(errorMessage);
        }

        if (!await repository.RatePlanAppliesToRoomAsync(command.RoomId, command.RatePlanId, cancellationToken))
        {
            var errorMessage = $"Rate plan with id {command.RatePlanId} is not applicable to room {command.RoomId}.";
            throw new NotFoundException(errorMessage);
        }

        throw new NotImplementedException("Booking creation is not implemented yet.");
    }

    public async Task<SearchAvailabilityResultDto> SearchAvailabilityAsync(
        SearchAvailabilityQuery query,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Searching availability for hotel {HotelId}, {CheckIn} to {CheckOut}",
            query.HotelId,
            query.CheckIn,
            query.CheckOut);

        var childrenCount = query.ChildrenAges?.Count ?? 0;
        var availableHotelRoomsWithRatePlans = await repository.GetAvailableHotelRoomsWithRatePlans(
            query.HotelId,
            query.CheckIn,
            query.CheckOut,
            query.Adults,
            childrenCount,
            cancellationToken);
        if (availableHotelRoomsWithRatePlans.Count == 0)
        {
            logger.LogWarning("No available room found for hotel {HotelId}", query.HotelId);

            var errorMessage = $"No available room found for hotel {query.HotelId}.";
            throw new NotFoundException(errorMessage);
        }

        var nights = query.CheckOut.DayNumber - query.CheckIn.DayNumber;
        var availableHotelRoomsWithRatePlanOffers = CalculateRoomRates(
            availableHotelRoomsWithRatePlans,
            nights);

        return new SearchAvailabilityResultDto(availableHotelRoomsWithRatePlanOffers);
    }

    private IReadOnlyList<RoomDto> CalculateRoomRates(
        IReadOnlyList<Room> rooms,
        int nights)
    {
        return rooms
            .Select(room => CalculateRoomRatePlanOffers(room, nights))
            .ToList();
    }

    private RoomDto CalculateRoomRatePlanOffers(
        Room room,
        int nights)
    {
        var ratePlanOffers = room.RoomRatePlans
            .Select(ratePlan => CalculateRatePlanOffer(ratePlan, nights))
            .ToList();

        return new RoomDto(
            room.Id,
            room.Name,
            ratePlanOffers);
    }

    private RatePlanOfferDto CalculateRatePlanOffer(
        RoomRatePlan roomRatePlan,
        int nights)
    {
        var ratePlan = roomRatePlan.RatePlan;
        var totalPrice = new Money(
            ratePlan.PricePerNight.Amount * nights,
            ratePlan.PricePerNight.Currency);
        var policyDto = new CancellationPolicyDto(
            ratePlan.CancellationPolicyType,
            ratePlan.CancellationPolicyType == CancellationPolicyType.FreeCancellation
                ? ratePlan.FreeCancellationInDays
                : null);
        var mealPlanDto = ratePlan.MealPlan.HasValue
            ? new MealPlanDto(ratePlan.MealPlan.Value, MealDescriptions[ratePlan.MealPlan.Value])
            : null;

        var resultOffer = new RatePlanOfferDto(
            roomRatePlan.RatePlanId,
            ratePlan.Name,
            totalPrice,
            policyDto,
            mealPlanDto);
        return resultOffer;
    }
}