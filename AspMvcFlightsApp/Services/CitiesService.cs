using AspMvcFlightsApp.Data;
using AspMvcFlightsApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AspMvcFlightsApp.Services;

public interface ICitiesService
{
    Task<List<DataCity>> GetCities();
    Task<string[]> GetLargestCitiesNames();
    Task<DataCity> GetCityById(int id);
    Task CreateCity(DataCity city);
    Task UpdateCity(DataCity city);
    Task DeleteCity(int id);
    Task<int> CitiesCount();
}
public class CitiesService(ApplicationDbContext dbContext) : ICitiesService
{
    public async Task<List<DataCity>> GetCities()
    {
        var cities = await dbContext.Cities
            .AsNoTracking()
            .ToListAsync();
        
        return cities;
    }

    public async Task<string[]> GetLargestCitiesNames()
    {
        var largestCities = await dbContext.Cities
            .AsNoTracking()
            .Include(c => c.Airports)
            .OrderByDescending(c => c.Airports.Count)
            .Select(c => c.Title)
            .Take(10)
            .ToArrayAsync();

        return largestCities;
    }

    public async Task<DataCity> GetCityById(int id)
    {
        var city = await dbContext.Cities
            .AsNoTracking()
            .SingleOrDefaultAsync(c => c.Id == id)
            ?? throw new NullReferenceException();

        return city;
    }
    public async Task CreateCity(DataCity city)
    {
        await dbContext.Cities.AddAsync(city);
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateCity(DataCity city)
    {
        dbContext.Cities.Update(city);
        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteCity(int id)
    {
        var deletedRows = await dbContext.Cities
            .Where(c => c.Id == id)
            .ExecuteDeleteAsync();

        if (deletedRows != 1)
        {
            throw new Exception("Failed to delete city");
        }
    }

    public async Task<int> CitiesCount()
    {
        return await dbContext.Cities.CountAsync();
    }
}