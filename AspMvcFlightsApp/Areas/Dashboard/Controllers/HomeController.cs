using AspMvcFlightsApp.Models;
using AspMvcFlightsApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace AspMvcFlightsApp.Areas.Dashboard.Controllers;

[Area("Dashboard")]
public class HomeController(ICitiesService citiesService, IAirportsService airportsService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var citiesCount = await citiesService.CitiesCount();
        var airportCount = await airportsService.AirportsCount();

        var largestCities = await citiesService.GetLargestCitiesNames();
            
        return View(new DashboardVm(citiesCount, airportCount, largestCities));
    }
}