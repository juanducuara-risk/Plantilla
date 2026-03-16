namespace RiskConsulting.Domain.Exceptions;

public class FormularioNotFoundException : NotFoundException
{
    public FormularioNotFoundException(int idFormulario)
        : base("FORMULARIO_NOT_FOUND", $"El formulario con ID {idFormulario} no existe.")
    {
    }
}
