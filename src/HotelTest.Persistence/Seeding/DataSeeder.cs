using HotelTest.Domain.Entities;
using HotelTest.Domain.Enums;
using HotelTest.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace HotelTest.Persistence.Seeding;

public static class DataSeeder
{
    public static void Seed(DbContext context) =>
        SeedAsync(context).GetAwaiter().GetResult();

    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Set<Hotel>().AnyAsync(cancellationToken))
        {
            return;
        }

        var hotel1 = new Hotel { Name = "Grand Kyiv Hotel" };
        var hotel2 = new Hotel { Name = "Lviv Boutique Hotel" };

        var ratePlanNonRefundable = new RatePlan
        {
            Name = "Non-Refundable",
            PricePerNight = new Money(100m, Currency.Eur),
            CancellationPolicyType = CancellationPolicyType.NonRefundable,
            MealPlan = MealPlanType.Breakfast
        };

        var ratePlanFlexible = new RatePlan
        {
            Name = "Flexible",
            PricePerNight = new Money(120m, Currency.Eur),
            CancellationPolicyType = CancellationPolicyType.FreeCancellation,
            FreeCancellationInDays = 7
        };

        var ratePlanAllInclusive = new RatePlan
        {
            Name = "All Inclusive",
            PricePerNight = new Money(200m, Currency.Eur),
            CancellationPolicyType = CancellationPolicyType.FreeCancellation,
            FreeCancellationInDays = 3,
            MealPlan = MealPlanType.AllInclusive
        };

        var ratePlanUah = new RatePlan
        {
            Name = "Standard UAH",
            PricePerNight = new Money(2500m, Currency.Uah),
            CancellationPolicyType = CancellationPolicyType.NonRefundable,
            MealPlan = MealPlanType.Breakfast
        };

        var ratePlanUsd = new RatePlan
        {
            Name = "Premium USD",
            PricePerNight = new Money(150m, Currency.Usd),
            CancellationPolicyType = CancellationPolicyType.FreeCancellation,
            FreeCancellationInDays = 5
        };

        var h1Rooms = new[]
        {
            new Room { Name = "Standard 101", MaxAdults = 2, MaxChildren = 1, Hotel = hotel1 },
            new Room { Name = "Standard 102", MaxAdults = 2, MaxChildren = 1, Hotel = hotel1 },
            new Room { Name = "Deluxe 201", MaxAdults = 2, MaxChildren = 2, Hotel = hotel1 },
            new Room { Name = "Suite 301", MaxAdults = 3, MaxChildren = 2, Hotel = hotel1 }
        };

        var h2Rooms = new[]
        {
            new Room { Name = "Classic 11", MaxAdults = 2, MaxChildren = 1, Hotel = hotel2 },
            new Room { Name = "Premium 12", MaxAdults = 2, MaxChildren = 2, Hotel = hotel2 }
        };

        context.Set<Hotel>().AddRange(hotel1, hotel2);
        context.Set<RatePlan>().AddRange(
            ratePlanNonRefundable,
            ratePlanFlexible,
            ratePlanAllInclusive,
            ratePlanUah,
            ratePlanUsd);
        context.Set<Room>().AddRange(h1Rooms);
        context.Set<Room>().AddRange(h2Rooms);

        await context.SaveChangesAsync(cancellationToken);

        var roomRatePlans = new List<RoomRatePlan>
        {
            new() { RoomId = h1Rooms[0].Id, RatePlanId = ratePlanNonRefundable.Id },
            new() { RoomId = h1Rooms[0].Id, RatePlanId = ratePlanFlexible.Id },
            new() { RoomId = h1Rooms[1].Id, RatePlanId = ratePlanNonRefundable.Id },
            new() { RoomId = h1Rooms[1].Id, RatePlanId = ratePlanFlexible.Id },
            new() { RoomId = h1Rooms[2].Id, RatePlanId = ratePlanNonRefundable.Id },
            new() { RoomId = h1Rooms[2].Id, RatePlanId = ratePlanFlexible.Id },
            new() { RoomId = h1Rooms[2].Id, RatePlanId = ratePlanAllInclusive.Id },
            new() { RoomId = h1Rooms[3].Id, RatePlanId = ratePlanNonRefundable.Id },
            new() { RoomId = h1Rooms[3].Id, RatePlanId = ratePlanFlexible.Id },
            new() { RoomId = h1Rooms[3].Id, RatePlanId = ratePlanAllInclusive.Id },
            new() { RoomId = h2Rooms[0].Id, RatePlanId = ratePlanUah.Id },
            new() { RoomId = h2Rooms[1].Id, RatePlanId = ratePlanUah.Id },
            new() { RoomId = h2Rooms[1].Id, RatePlanId = ratePlanUsd.Id }
        };

        context.Set<RoomRatePlan>().AddRange(roomRatePlans);

        var bookings = new[]
        {
            new Booking
            {
                RoomId = h1Rooms[0].Id,
                RatePlanId = ratePlanNonRefundable.Id,
                CheckIn = new DateOnly(2026, 7, 1),
                CheckOut = new DateOnly(2026, 7, 5),
                Adults = 2,
                Status = BookingStatus.Confirmed,
                CreatedAt = DateTimeOffset.UtcNow
            },
            new Booking
            {
                RoomId = h1Rooms[2].Id,
                RatePlanId = ratePlanFlexible.Id,
                CheckIn = new DateOnly(2026, 8, 10),
                CheckOut = new DateOnly(2026, 8, 15),
                Adults = 2,
                ChildrenAges = [8],
                Status = BookingStatus.Confirmed,
                CreatedAt = DateTimeOffset.UtcNow
            }
        };

        context.Set<Booking>().AddRange(bookings);
        await context.SaveChangesAsync(cancellationToken);
    }
}
