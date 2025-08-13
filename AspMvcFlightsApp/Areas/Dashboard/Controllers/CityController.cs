using System.Text;
using AspMvcFlightsApp.Models;
using AspMvcFlightsApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace AspMvcFlightsApp.Areas.Dashboard.Controllers;

[Area("Dashboard")]
public class CityController(ICitiesService citiesService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var cities = await citiesService.GetCities();
        return View(cities);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(string title)
    {
        if (ModelState.IsValid)
        {
            var city = new DataCity
            {
                Title = title
            };
            await citiesService.CreateCity(city);
            return RedirectToAction("Index");
        }
            
        var errorMessage = new StringBuilder();
        foreach (var prop in ModelState)
        {
            if (prop.Value.ValidationState == ModelValidationState.Invalid)
            {
                errorMessage.Append($"Prop {prop.Key}: {prop.Value.Errors[0].ErrorMessage}\n");
            }      
        }
                
        return Content($"Не задана необходимая информация:\n{errorMessage}");
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var city = await citiesService.GetCityById(id.Value);
            
        return View(city);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(DataCity city)
    {
        await citiesService.UpdateCity(city);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }
        
        await citiesService.DeleteCity(id.Value);
            
        return RedirectToAction("Index");
    }
}