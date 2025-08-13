using AspMvcFlightsApp.Data;
using AspMvcFlightsApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AspMvcFlightsApp.Services;

public interface IAirportsService
{
    Task<List<DataAirport>> GetAirportsWithCities();
    Task<DataAirport> GetAirportWithCityById(int id);
    Task CreateAirport(DataAirport airport);
    Task UpdateAirport(DataAirport airport);
    Task DeleteAirport(int id);
    Task<int> AirportsCount();
}

public class AirportsService(ApplicationDbContext dbContext) : IAirportsService
{
    public async Task<List<DataAirport>> GetAirportsWithCities()
    {
        var airports = await dbContext.Airports
            .AsNoTracking()
            .Include(a => a.City)
            .ToListAsync();
        
        return airports;
    }

    public async Task<DataAirport> GetAirportWithCityById(int id)
    {
        var airport = await dbContext.Airports
            .AsNoTracking()
            .Include(a => a.City)
            .SingleOrDefaultAsync(a => a.Id == id) 
            ?? throw new Exception("Airport not found");
        
        return airport;
    }

    public async Task CreateAirport(DataAirport airport)
    {
        await dbContext.Airports.AddAsync(airport);
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateAirport(DataAirport airport)
    {
        dbContext.Update(airport);
        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteAirport(int id)
    {
        int deletedRows = await dbContext.Airports
            .Where(a => a.Id == id)
            .ExecuteDeleteAsync();

        if (deletedRows != 1)
        {
            throw new Exception($"Unable to delete airport");
        }
    }

    public async Task<int> AirportsCount()
    {
        return await dbContext.Airports.CountAsync(); 
    }
}