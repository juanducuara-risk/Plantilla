namespace RiskConsulting.Domain.Entities.Declaraciones;

public class TipoDeclaracion
{
    public int IdTipoDeclaracion { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool EsObligatoria { get; set; }
    public bool Activa { get; set; }
    public int Orden { get; set; }
}
