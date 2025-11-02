using BikeRentApi.Features.Bikes.Data;
using BikeRentApi.Features.Bikes.Entities;
using BikeRentApi.Features.Bikes.Models;

namespace BikeRentApi.Features.Bikes.Services;

public class BikeService(IBikeRepository bikeRepository) : IBikeService
{
    public List<BikeDto> ReadAll()
    {
        return bikeRepository.GetAll()
            .Select(bike => new BikeDto { Id = bike.Id, Model = bike.Model, IsAvailable = bike.IsAvailable })
            .ToList();
    }
    
    public BikeDto? ReadById(Guid bikeId)
    {
        Bike? bike = bikeRepository.Get(bikeId);

        return bike == null ? null : new BikeDto { Id = bike.Id, Model = bike.Model, IsAvailable = bike.IsAvailable };
    }

    public void Create(BikeDto newBike)
    {
        if (newBike.Id != Guid.Empty)
        {
            throw new ArgumentException("Validation error: Cannot create a bike with empty identifier field.");
        }
        
        if (string.IsNullOrWhiteSpace(newBike.Model))
        {
            throw new ArgumentException("Validation error: Cannot create a bike with nullable or white spaced model name.");
        }
        
        if (newBike.LastMaintenanceDate.Date >= DateTimeOffset.Now.Date)
        {
            throw new ArgumentException("Validation error: Cannot create a bike with maintenance date further than current date.");
        }
        
        try
        {
            bikeRepository.Add(
                new Bike
                {
                    Id = newBike.Id,
                    Model = newBike.Model,
                    IsAvailable = newBike.IsAvailable,
                    LastMaintenanceDate = newBike.LastMaintenanceDate
                });
        }
        catch (InvalidOperationException exception) when (exception.Message.Contains("already exists"))
        {
            throw new InvalidOperationException("Creation error: Cannot create a bike that already created.", exception);
        }
    }

    public bool TryCreate(BikeDto newBike)
    {
        if (newBike.Id != Guid.Empty)
        {
            throw new ArgumentException("Validation error: Cannot create a bike with empty identifier field.");
        }
        
        if (string.IsNullOrWhiteSpace(newBike.Model))
        {
            throw new ArgumentException("Validation error: Cannot create a bike with nullable or white spaced model name.");
        }
        
        if (newBike.LastMaintenanceDate.Date >= DateTimeOffset.Now.Date)
        {
            throw new ArgumentException("Validation error: Cannot create a bike with maintenance date further than current date.");
        }
        
        return bikeRepository.TryAdd(
            new Bike
            {
                Id = newBike.Id,
                Model = newBike.Model,
                IsAvailable = newBike.IsAvailable,
                LastMaintenanceDate = newBike.LastMaintenanceDate
            });
    }

    public void Update(BikeDto updatedBike)
    {
        if (updatedBike.Id != Guid.Empty)
        {
            throw new ArgumentException("Validation error: Cannot update a bike with new empty identifier field.");
        }
        
        if (string.IsNullOrWhiteSpace(updatedBike.Model))
        {
            throw new ArgumentException("Validation error: Cannot create a bike with new nullable or white spaced model name.");
        }
        
        if (updatedBike.LastMaintenanceDate.Date >= DateTimeOffset.Now.Date)
        {
            throw new ArgumentException("Validation error: Cannot create a bike with new maintenance date further than current date.");
        }
        
        try
        {
            bikeRepository.Update(
                new Bike
                {
                    Id = updatedBike.Id,
                    Model = updatedBike.Model,
                    IsAvailable = updatedBike.IsAvailable,
                    LastMaintenanceDate = updatedBike.LastMaintenanceDate
                });
        }
        catch (InvalidOperationException exception) when (exception.Message.Contains("doesn't have"))
        {
            throw new InvalidOperationException("Creation error: Cannot update a bike that doesn't exists.", exception);
        }
    }

    public void Remove(Guid removeBikeId)
    {
        if (removeBikeId != Guid.Empty)
        {
            throw new ArgumentException("Validation error: Cannot delete a bike by empty identifier field.");
        }
        
        try
        {
            bikeRepository.Delete(removeBikeId);
        }
        catch (InvalidOperationException exception) when (exception.Message.Contains("doesn't have"))
        {
            throw new InvalidOperationException("Creation error: Cannot remove a bike that doesn't exists.", exception);
        }
    }
}
