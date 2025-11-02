namespace BikeRentApi.Features.Bikes.Exceptions;

public class DuplicateRecordException(string message) : Exception(message);
