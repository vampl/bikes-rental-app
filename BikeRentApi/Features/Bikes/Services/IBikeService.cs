using BikeRentApi.Common;
using BikeRentApi.Features.Bikes.Models;

namespace BikeRentApi.Features.Bikes.Services;

public interface IBikeService
{
    List<BikeDto> ReadAll();
    
    BikeDto? ReadById(Guid bikeId);

    Result<BikeDto> Create(BikeDto newBike);

    Result<BikeDto> Update(BikeDto updatedBike);
    
    Result<BikeDto> Remove(Guid removeBikeId);
}
