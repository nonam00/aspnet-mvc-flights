using AspMvcFlightsApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AspMvcFlightsApp.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<DataCity> Cities { get; init; } = null!;
    public DbSet<DataAirport> Airports { get; init; } = null!;
    public DbSet<DataAirline> Airlines { get; init; } = null!;
    public DbSet<DataFlight> Flights { get; init; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}