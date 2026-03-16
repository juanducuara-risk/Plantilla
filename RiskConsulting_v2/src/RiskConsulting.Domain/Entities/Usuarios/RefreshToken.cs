namespace RiskConsulting.Domain.Entities.Usuarios;

public class RefreshToken
{
    public int Id { get; set; }
    public string Token { get; set; } = string.Empty;
    public int? IdUsuario { get; set; }
    public int? IdUsuarioExterno { get; set; }
    public DateTime Expira { get; set; }
    public bool Revocado { get; set; }
    public DateTime FechaCreacion { get; set; }
}
