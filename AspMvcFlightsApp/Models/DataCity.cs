using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace AspMvcFlightsApp.Models;

public class DataCity
{
    public int Id { get; set; }

    [Display(Name = "Название Города")]
    [Required(ErrorMessage = "Название города обязательно")]
    [DataType(DataType.Text)]
    public string Title { get; set; } = null!;
    public IList<DataAirport> Airports { get; set; } = default!;
}