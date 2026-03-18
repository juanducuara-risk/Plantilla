namespace RiskConsulting.Domain.Enums;

public enum EstadoFormularioEnum
{
    Guardado = 1,              // Formulario creado, en edición por la contraparte
    RevisionDM = 2,            // Enviado al VerificadorDM para revisión
    Aprobado = 3,              // Aprobado definitivamente por VerificadorCompliance
    RevisionContraparte = 4,   // Devuelto al usuario para corrección (por DM o Compliance) — NO es rechazo
    Vencido = 5,               // Formulario expirado (365 días sin aprobación)
    Corregido = 6,             // Corregido por la contraparte después de RevisionContraparte
    RevisionCompliance = 7,    // Aprobado por DM, pendiente de revisión por Compliance
    Rechazado = 8,             // Rechazado definitivamente — no se puede corregir
    EsperaFirma = 9            // Reservado para uso futuro (firma electrónica)
}
