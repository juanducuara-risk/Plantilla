using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskConsulting.Domain.Entities.Formularios;

namespace RiskConsulting.Infrastructure.Persistence.Configurations;

public class PersonaNaturalConfiguration : IEntityTypeConfiguration<PersonaNatural>
{
    public void Configure(EntityTypeBuilder<PersonaNatural> builder)
    {
        builder.ToTable("PersonaNatural");

        builder.HasKey(x => x.IdPersonaNatural);

        builder.Property(x => x.PrimerNombre)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.PrimerApellido)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Email)
            .HasMaxLength(200);
    }
}
