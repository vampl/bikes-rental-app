using BikeRentApi.Features.Bikes.Entities;

namespace BikeRentApi.Features.Bikes.Data;

public interface IBikeRepository
{
    List<Bike> GetAll();
    
    Bike? Get(Guid bikeId);
    
    void Add(Bike newBike);
    
    bool TryAdd(Bike newBike);
    
    void Update(Bike updatedBike);
    
    void Delete(Guid removeBikeId);
}
