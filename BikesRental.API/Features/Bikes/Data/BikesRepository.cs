using BikesRental.API.Features.Bikes.Entities;
using BikesRental.API.Features.Bikes.Exceptions;
using BikesRental.API.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BikesRental.API.Features.Bikes.Data;

public class BikesRepository(AppDbContext context) : IBikesRepository
{
    public List<Bike> GetAll()
    {
        return context.Bikes
            .AsNoTracking()
            .ToList();
    }

    public Bike? Get(Guid bikeId)
    {
        return context.Bikes
            .AsNoTracking()
            .FirstOrDefault(bike => bike.Id == bikeId);
    }

    public void Add(Bike newBike)
    {
        if (context.Bikes.Any(bike => bike.Id == newBike.Id))
        {
            throw new DuplicateRecordException(
                $"{nameof(AppContext)}.{nameof(context.Bikes)} already contains record behind {newBike.Id}");
        }
        
        context.Bikes.Add(newBike);
        
        context.SaveChanges();
    }

    public void Update(Bike updatedBike)
    {
        Bike? existingBike = context.Bikes.FirstOrDefault(bike => bike.Id == updatedBike.Id);
        
        if (existingBike == null)
        {
            throw new NotFoundRecordException(
                $"{nameof(AppContext)}.{nameof(context.Bikes)} doesn't have any record behind {updatedBike.Id}");
        }
        
        existingBike.Model =  updatedBike.Model;
        existingBike.IsAvailable = updatedBike.IsAvailable;
        existingBike.LastMaintenanceDate = updatedBike.LastMaintenanceDate;
        
        context.Bikes.Update(existingBike);
        context.SaveChanges();
    }

    public void Delete(Guid removeBikeId)
    {
        Bike? existingBike = context.Bikes.FirstOrDefault(bike => bike.Id == removeBikeId);
        
        if (existingBike == null)
        {
            throw new NotFoundRecordException(
                $"{nameof(AppContext)}.{nameof(context.Bikes)} doesn't have any record behind {removeBikeId}");
        }
        
        context.Bikes.Remove(existingBike);
        context.SaveChanges();
    }
}
