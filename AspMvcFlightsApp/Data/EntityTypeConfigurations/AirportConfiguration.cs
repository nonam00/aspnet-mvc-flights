using AspMvcFlightsApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AspMvcFlightsApp.Data.EntityTypeConfigurations;

public class AirportConfiguration : IEntityTypeConfiguration<DataAirport>
{
    public void Configure(EntityTypeBuilder<DataAirport> builder)
    {
        builder.HasOne(a => a.City)
            .WithMany(c => c.Airports)
            .HasForeignKey(a => a.CityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}