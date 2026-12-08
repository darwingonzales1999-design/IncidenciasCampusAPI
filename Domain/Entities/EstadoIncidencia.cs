namespace Domain.Entities;

/// <summary>Reglas propias del negocio: estados válidos y sus transiciones.</summary>
public static class EstadoIncidencia
{
    public const string Abierta = "Abierta";
    public const string EnProceso = "EnProceso";
    public const string Resuelta = "Resuelta";

    /// <summary>
    /// Solo se permite Abierta → EnProceso → Resuelta.
    /// Mantener el mismo estado es válido (se editan otros campos sin cambiarlo).
    /// </summary>
    public static bool TransicionPermitida(string actual, string nuevo) =>
        actual == nuevo
        || (actual == Abierta && nuevo == EnProceso)
        || (actual == EnProceso && nuevo == Resuelta);
}