using System.ComponentModel.DataAnnotations;

namespace AspMvcFlightsApp.Models;

public class DataAirport
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название аэропорта обязательно")]
    public string Title { get; set; } = null!;

    [Required]
    public int CityId { get; set; }

    public DataCity City { get; set; }
        
}