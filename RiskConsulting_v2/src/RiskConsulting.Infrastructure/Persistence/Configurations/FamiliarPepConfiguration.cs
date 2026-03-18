using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskConsulting.Domain.Entities.Formularios;

namespace RiskConsulting.Infrastructure.Persistence.Configurations;

public class FamiliarPepConfiguration : IEntityTypeConfiguration<FamiliarPep>
{
    public void Configure(EntityTypeBuilder<FamiliarPep> builder)
    {
        builder.ToTable("FamiliarPep");
        builder.HasKey(x => x.IdFamiliarPep);
        builder.Property(x => x.IdFamiliarPep).ValueGeneratedOnAdd();

        builder.Property(x => x.NombreCompleto).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Documento).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Parentesco).HasMaxLength(100).IsRequired();
        builder.Property(x => x.CargoPep).HasMaxLength(200);
    }
}
