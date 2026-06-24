using FluentAssertions;
using HotelTest.Application.Availability.Queries;
using HotelTest.Application.Availability.Validators;
using Xunit;

namespace HotelTest.Tests;

public sealed class SearchAvailabilityQueryValidatorTests
{
    private readonly SearchAvailabilityQueryValidator _validator = new();

    [Fact]
    public void Should_fail_when_adults_is_zero()
    {
        var query = CreateValidQuery() with { Adults = 0 };

        var result = _validator.Validate(query);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Should_fail_when_stay_exceeds_30_days()
    {
        var checkIn = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));
        var query = CreateValidQuery() with
        {
            CheckIn = checkIn,
            CheckOut = checkIn.AddDays(31)
        };

        var result = _validator.Validate(query);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Should_fail_when_child_age_exceeds_18()
    {
        var query = CreateValidQuery() with { ChildrenAges = [ 19 ] };

        var result = _validator.Validate(query);

        result.IsValid.Should().BeFalse();
    }

    private static SearchAvailabilityQuery CreateValidQuery()
    {
        var checkIn = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));
        return new
            SearchAvailabilityQuery(1, checkIn, checkIn.AddDays(3), 2, null);
    }
}