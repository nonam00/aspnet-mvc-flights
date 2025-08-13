using AspMvcFlightsApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AspMvcFlightsApp.Data.EntityTypeConfigurations;

public class CityConfiguration : IEntityTypeConfiguration<DataCity>
{
    public void Configure(EntityTypeBuilder<DataCity> builder)
    {
    }
}