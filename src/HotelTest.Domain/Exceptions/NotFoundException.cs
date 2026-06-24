namespace HotelTest.Domain.Exceptions;

public sealed class NotFoundException(string errorMessage)
    : Exception(errorMessage)
{
}