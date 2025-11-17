using BikesRental.API.Features.Bikes.Entities;

namespace BikesRental.API.Features.Bikes.Data;

public interface IBikesRepository
{
    List<Bike> GetAll();
    
    Bike? Get(Guid bikeId);
    
    void Add(Bike newBike);
    
    void Update(Bike updatedBike);
    
    void Delete(Guid removeBikeId);
}
