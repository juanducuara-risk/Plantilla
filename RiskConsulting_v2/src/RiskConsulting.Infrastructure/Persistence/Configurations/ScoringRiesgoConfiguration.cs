using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskConsulting.Domain.Entities.Scoring;

namespace RiskConsulting.Infrastructure.Persistence.Configurations;

public class ScoringRiesgoConfiguration : IEntityTypeConfiguration<ScoringRiesgo>
{
    public void Configure(EntityTypeBuilder<ScoringRiesgo> builder)
    {
        builder.ToTable("ScoringRiesgo");
        builder.HasKey(x => x.IdScoring);
        builder.Property(x => x.IdScoring).ValueGeneratedOnAdd();
        builder.HasIndex(x => x.IdFormulario).IsUnique();
        builder.Property(x => x.FechaCalculo).IsRequired();
    }
}
