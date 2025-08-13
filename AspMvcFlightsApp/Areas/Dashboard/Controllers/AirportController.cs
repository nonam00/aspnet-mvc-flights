using AspMvcFlightsApp.Models;
using AspMvcFlightsApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace AspMvcFlightsApp.Areas.Dashboard.Controllers;

[Area("Dashboard")]
public class AirportController(IAirportsService airportsService, ICitiesService citiesService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var airports = await airportsService.GetAirportsWithCities();
        return View(airports);
    }

    public async Task<IActionResult> Create()
    {
        var cities = await citiesService.GetCities();
        ViewBag.cities = cities;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(DataAirport airport)
    {
        await airportsService.CreateAirport(airport);
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var airport = await airportsService.GetAirportWithCityById(id.Value);

        var cities = await citiesService.GetCities();
                    
        ViewBag.cities = cities;
        return View(airport);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(DataAirport airport)
    {
        await airportsService.UpdateAirport(airport);
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }
        
        await airportsService.DeleteAirport(id.Value);
        
        return RedirectToAction("Index");
    }

    public IActionResult CheckCity(int id)
    {
        return Json(id > 0);
    }
}