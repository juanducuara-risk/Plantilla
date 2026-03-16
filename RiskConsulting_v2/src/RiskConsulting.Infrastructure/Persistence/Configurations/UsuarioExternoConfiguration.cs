using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskConsulting.Domain.Entities.Usuarios;

namespace RiskConsulting.Infrastructure.Persistence.Configurations;

public class UsuarioExternoConfiguration : IEntityTypeConfiguration<UsuarioExterno>
{
    public void Configure(EntityTypeBuilder<UsuarioExterno> builder)
    {
        builder.ToTable("Form_RegisterUsers");

        builder.HasKey(x => x.IdRegister);
        builder.Property(x => x.IdRegister).HasColumnName("id");

        builder.Property(x => x.Nombres)
            .HasColumnName("Nombre")
            .HasMaxLength(200)
            .IsRequired();

        // La tabla no tiene columna Apellidos — se ignora
        builder.Ignore(x => x.Apellidos);

        builder.Property(x => x.Identificacion)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.Email)
            .HasColumnName("CorreoUsuario")
            .HasMaxLength(200);

        builder.Property(x => x.PasswordHash)
            .HasColumnName("Contrasenia")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Activo)
            .HasColumnName("Estado");
    }
}
