using BikesRental.API.Common;
using BikesRental.API.Features.Bikes.Data;
using BikesRental.API.Features.Bikes.Entities;
using BikesRental.API.Features.Bikes.Exceptions;
using BikesRental.API.Features.Bikes.Models;

namespace BikesRental.API.Features.Bikes.Services;

public class BikesService(IBikesRepository bikesRepository) : IBikesService
{
    public List<BikeDto> ReadAll()
    {
        return bikesRepository.GetAll()
            .Select(bike => new BikeDto { Id = bike.Id, Model = bike.Model, IsAvailable = bike.IsAvailable })
            .ToList();
    }
    
    public BikeDto? ReadById(Guid bikeId)
    {
        Bike? bike = bikesRepository.Get(bikeId);

        return bike == null ? null : new BikeDto { Id = bike.Id, Model = bike.Model, IsAvailable = bike.IsAvailable };
    }

    public Result<BikeDto> Create(BikeDto newBike)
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
            bikesRepository.Add(
                new Bike
                {
                    Id = newBike.Id,
                    Model = newBike.Model,
                    IsAvailable = newBike.IsAvailable,
                    LastMaintenanceDate = newBike.LastMaintenanceDate
                });
            
            return Result<BikeDto>.Ok(newBike);
        }
        catch (DuplicateRecordException)
        {
            return Result<BikeDto>.Fail("Creation error: Cannot create a bike that already created.");
        }
    }

    public Result<BikeDto> Update(BikeDto updatedBike)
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
            bikesRepository.Update(
                new Bike
                {
                    Id = updatedBike.Id,
                    Model = updatedBike.Model,
                    IsAvailable = updatedBike.IsAvailable,
                    LastMaintenanceDate = updatedBike.LastMaintenanceDate
                });
            
            return Result<BikeDto>.Ok();
        }
        catch (NotFoundRecordException)
        {
            return Result<BikeDto>.Fail(error: "Edition error: Cannot update a bike that doesn't exists.");
        }
    }

    public Result<BikeDto> Remove(Guid removeBikeId)
    {
        if (removeBikeId != Guid.Empty)
        {
            throw new ArgumentException("Validation error: Cannot delete a bike by empty identifier field.");
        }
        
        try
        {
            bikesRepository.Delete(removeBikeId);
            
            return Result<BikeDto>.Ok();
        }
        catch (InvalidOperationException)
        {
            return Result<BikeDto>.Fail("Removal error: Cannot remove a bike that doesn't exists.");
        }
    }
}
