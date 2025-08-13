using AspMvcFlightsApp.Data;
using AspMvcFlightsApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspMvcFlightsApp.Controllers;

public class HomeController(ApplicationDbContext dbContext) : Controller
{
    private readonly ApplicationDbContext _dbContext = dbContext;
    public async Task<IActionResult> Index(AirportSortType sortType = AirportSortType.TitleAsc)
    {
        IQueryable<DataAirport> airports = _dbContext.Airports
            .AsNoTracking()
            .Include(a => a.City);

        ViewBag.titleSort = sortType == AirportSortType.TitleAsc
            ? AirportSortType.TitleDesc 
            : AirportSortType.TitleAsc;
            
        ViewBag.citySort = sortType == AirportSortType.CityAsc
            ? AirportSortType.CityDesc
            : AirportSortType.CityAsc;

        airports = sortType switch
        {
            AirportSortType.TitleAsc => airports.OrderBy(a => a.Title),
            AirportSortType.TitleDesc => airports.OrderByDescending(a => a.Title),
            AirportSortType.CityAsc => airports.OrderBy(a => a.City.Title),
            AirportSortType.CityDesc => airports.OrderByDescending(a => a.City.Title),
            _ => throw new InvalidOperationException()
        };
        return View(await airports.ToListAsync());
    }
}