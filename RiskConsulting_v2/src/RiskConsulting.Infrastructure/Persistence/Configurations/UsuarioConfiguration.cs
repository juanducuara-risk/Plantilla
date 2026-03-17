using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskConsulting.Domain.Entities.Usuarios;

namespace RiskConsulting.Infrastructure.Persistence.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuario");

        builder.HasKey(x => x.IdUsuario);
        builder.Property(x => x.IdUsuario).HasColumnName("Id");

        builder.Property(x => x.NombreCompleto)
            .HasColumnName("Nombres")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Usuario1)
            .HasColumnName("Usuario")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.PasswordHash)
            .HasColumnName("Password")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.IdRol)
            .HasColumnName("IdRol")
            .IsRequired();

        builder.Property(x => x.Activo)
            .HasColumnName("Estado");

        builder.Property(x => x.UltimoAcceso)
            .HasColumnName("FechaModificacion");
    }
}
