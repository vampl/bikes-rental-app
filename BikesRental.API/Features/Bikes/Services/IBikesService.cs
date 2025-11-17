using BikesRental.API.Common;
using BikesRental.API.Features.Bikes.Models;

namespace BikesRental.API.Features.Bikes.Services;

public interface IBikesService
{
    List<BikeDto> ReadAll();
    
    BikeDto? ReadById(Guid bikeId);

    Result<BikeDto> Create(BikeDto newBike);

    Result<BikeDto> Update(BikeDto updatedBike);
    
    Result<BikeDto> Remove(Guid removeBikeId);
}
