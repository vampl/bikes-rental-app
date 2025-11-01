namespace BikeRentApi.Feature.Bikes;

public interface IBikeService
{
    List<BikeDto> ReadAll();
    BikeDto? ReadById(Guid bikeId);
    void Create(BikeDto newBike);
    bool TryCreate(BikeDto newBike);
    void Update(BikeDto updatedBike);
    void Remove(Guid removeBikeId);
}
