namespace BikeRentApi.Feature.Bikes;

public interface IBikeRepository
{
    IList<Bike> GetAll();
    
    Bike? Get(Guid bikeId);
    
    void Add(Bike newBike);
    
    bool TryAdd(Bike newBike);
    
    void Update(Bike bikeToUpdate);
    
    void Delete(Bike bikeToUpdate);
}
