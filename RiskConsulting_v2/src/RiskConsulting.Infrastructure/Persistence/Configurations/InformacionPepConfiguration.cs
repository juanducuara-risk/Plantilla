using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskConsulting.Domain.Entities.Formularios;

namespace RiskConsulting.Infrastructure.Persistence.Configurations;

public class InformacionPepConfiguration : IEntityTypeConfiguration<InformacionPep>
{
    public void Configure(EntityTypeBuilder<InformacionPep> builder)
    {
        builder.ToTable("InformacionPep");
        builder.HasKey(x => x.IdInfoPep);
        builder.Property(x => x.IdInfoPep).ValueGeneratedOnAdd();

        builder.Property(x => x.CargoPep).HasMaxLength(200);
        builder.Property(x => x.EntidadPep).HasMaxLength(200);

        builder.HasOne(x => x.Formulario)
               .WithOne()
               .HasForeignKey<InformacionPep>(x => x.IdFormulario);

        builder.HasMany(x => x.Familiares)
               .WithOne(x => x.InformacionPep)
               .HasForeignKey(x => x.IdInfoPep);
    }
}
