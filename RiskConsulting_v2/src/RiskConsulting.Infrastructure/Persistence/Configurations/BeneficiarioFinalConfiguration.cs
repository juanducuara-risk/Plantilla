using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskConsulting.Domain.Entities.Formularios;

namespace RiskConsulting.Infrastructure.Persistence.Configurations;

public class BeneficiarioFinalConfiguration : IEntityTypeConfiguration<BeneficiarioFinal>
{
    public void Configure(EntityTypeBuilder<BeneficiarioFinal> builder)
    {
        builder.ToTable("BeneficiarioFinal");
        builder.HasKey(x => x.IdBeneficiario);
        builder.Property(x => x.IdBeneficiario).ValueGeneratedOnAdd();

        builder.Property(x => x.NombreCompleto).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Documento).HasMaxLength(20).IsRequired();
        builder.Property(x => x.PorcentajeControl).HasColumnType("decimal(5,2)").IsRequired();

        builder.HasOne(x => x.Formulario)
               .WithMany()
               .HasForeignKey(x => x.IdFormulario);
    }
}
