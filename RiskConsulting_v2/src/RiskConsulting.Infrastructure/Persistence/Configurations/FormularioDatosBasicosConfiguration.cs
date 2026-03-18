using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskConsulting.Domain.Entities.Formularios;

namespace RiskConsulting.Infrastructure.Persistence.Configurations;

public class FormularioDatosBasicosConfiguration : IEntityTypeConfiguration<FormularioDatosBasicos>
{
    public void Configure(EntityTypeBuilder<FormularioDatosBasicos> builder)
    {
        builder.ToTable("FormularioDatosBasicos");

        builder.HasKey(x => x.IdFormulario);
        builder.Property(x => x.IdFormulario).ValueGeneratedOnAdd();

        builder.Property(x => x.Documento)
            .HasMaxLength(20)
            .IsRequired();

        builder.HasOne(x => x.PersonaNatural)
            .WithOne(x => x.Formulario)
            .HasForeignKey<PersonaNatural>(x => x.IdFormulario);

        builder.HasOne(x => x.PersonaJuridica)
            .WithOne(x => x.Formulario)
            .HasForeignKey<PersonaJuridica>(x => x.IdFormulario);

        builder.HasOne(x => x.InformacionFinanciera)
            .WithOne(x => x.Formulario)
            .HasForeignKey<InformacionFinanciera>(x => x.IdFormulario);

        builder.HasOne(x => x.InformacionPep)
            .WithOne(x => x.Formulario)
            .HasForeignKey<InformacionPep>(x => x.IdFormulario);

        builder.HasMany(x => x.Accionistas)
            .WithOne(x => x.Formulario)
            .HasForeignKey(x => x.IdFormulario);

        builder.HasMany(x => x.DeclaracionesFormulario)
            .WithOne()
            .HasForeignKey(x => x.IdFormulario);
    }
}
