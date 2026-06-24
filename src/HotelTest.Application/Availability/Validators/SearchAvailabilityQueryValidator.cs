using FluentValidation;
using HotelTest.Application.Availability.Queries;

namespace HotelTest.Application.Availability.Validators;

public sealed class SearchAvailabilityQueryValidator : AbstractValidator<SearchAvailabilityQuery>
{
    public SearchAvailabilityQueryValidator()
    {
        RuleFor(x => x.HotelId)
            .GreaterThan(0);

        RuleFor(x => x.Adults)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.CheckOut)
            .GreaterThan(x => x.CheckIn)
            .WithMessage("Check-out date must be after check-in date.");

        RuleFor(x => x.CheckIn)
            .Must(checkIn => checkIn >= DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Check-in cannot be in the past.");

        RuleFor(x => x.CheckIn)
            .Must(checkIn => checkIn <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1)))
            .WithMessage("Check-in cannot be more than 1 year in advance.");

        RuleFor(x => x)
            .Must(x => x.CheckOut.DayNumber - x.CheckIn.DayNumber <= 30)
            .WithMessage("Maximum stay duration is 30 days.");

        RuleForEach(x => x.ChildrenAges)
            .InclusiveBetween(0, 18)
            .When(x => x.ChildrenAges is not null);
    }
}