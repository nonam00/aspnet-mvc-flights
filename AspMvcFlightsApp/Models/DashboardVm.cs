namespace AspMvcFlightsApp.Models;

public record struct DashboardVm(int CitiesCount, int AirportsCount, string[] LargestCities);