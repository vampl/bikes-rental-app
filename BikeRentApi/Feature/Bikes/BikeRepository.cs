using BikeRentApi.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BikeRentApi.Feature.Bikes;

public class BikeRepository(AppDbContext context) : IBikeRepository
{
    public IList<Bike> GetAll()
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
            throw new InvalidOperationException(
                $"{nameof(AppContext)}.{nameof(context.Bikes)} already contains record behind {newBike.Id}");
        }
        
        context.Bikes.Add(newBike);
        
        context.SaveChanges();
    }

    public bool TryAdd(Bike newBike)
    {
        if (context.Bikes.Any(bike => bike.Id == newBike.Id))
        {
            return false;
        }
        
        context.Bikes.Add(newBike);
        
        context.SaveChanges();

        return true;
    }

    public void Update(Bike bikeToUpdate)
    {
        Bike? existingBike = context.Bikes.FirstOrDefault(bike => bike.Id == bikeToUpdate.Id);
        
        if (existingBike == null)
        {
            throw new InvalidOperationException(
                $"{nameof(AppContext)}.{nameof(context.Bikes)} doesn't have any record behind {bikeToUpdate.Id}");
        }
        
        existingBike.Model =  bikeToUpdate.Model;
        existingBike.IsAvailable = bikeToUpdate.IsAvailable;
        existingBike.LastMaintenanceDate = bikeToUpdate.LastMaintenanceDate;
        
        context.Bikes.Update(existingBike);
        context.SaveChanges();
    }

    public void Delete(Bike bikeToUpdate)
    {
        Bike? existingBike = context.Bikes.FirstOrDefault(bike => bike.Id == bikeToUpdate.Id);
        
        if (existingBike == null)
        {
            throw new InvalidOperationException(
                $"{nameof(AppContext)}.{nameof(context.Bikes)} doesn't have any record behind {bikeToUpdate.Id}");
        }
        
        context.Bikes.Remove(existingBike);
        context.SaveChanges();
    }
}
