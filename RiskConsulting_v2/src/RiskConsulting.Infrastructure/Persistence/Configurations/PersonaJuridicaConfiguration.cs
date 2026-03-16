using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskConsulting.Domain.Entities.Formularios;

namespace RiskConsulting.Infrastructure.Persistence.Configurations;

public class PersonaJuridicaConfiguration : IEntityTypeConfiguration<PersonaJuridica>
{
    public void Configure(EntityTypeBuilder<PersonaJuridica> builder)
    {
        builder.ToTable("PersonaJuridica");

        builder.HasKey(x => x.IdPersonaJuridica);

        builder.Property(x => x.RazonSocial)
            .HasMaxLength(300)
            .IsRequired();
    }
}
