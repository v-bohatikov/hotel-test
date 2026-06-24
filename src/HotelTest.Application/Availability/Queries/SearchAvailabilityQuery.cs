using HotelTest.Application.Availability.Dtos;
using Mediator;

namespace HotelTest.Application.Availability.Queries;

public sealed record SearchAvailabilityQuery(
    long HotelId,
    DateOnly CheckIn,
    DateOnly CheckOut,
    int Adults,
    IReadOnlyList<int>? ChildrenAges) : IRequest<SearchAvailabilityResultDto>;