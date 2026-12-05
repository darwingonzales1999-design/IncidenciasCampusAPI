namespace Domain.Entities;

public class Incidencia
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;

    // Relación con el catálogo
    public int CategoriaId { get; set; }
    public CategoriaIncidencia? Categoria { get; set; }

    // Dónde ocurre
    public string Edificio { get; set; } = string.Empty;
    public string Aula { get; set; } = string.Empty;

    public string Prioridad { get; set; } = "Media";   // Baja | Media | Alta
    public string Estado { get; set; } = "Abierta";    // Abierta | EnProceso | Resuelta
    public string ReportadoPor { get; set; } = string.Empty;

    // Rutas de los archivos en el servidor (opcionales)
    public string? FotoRuta { get; set; }
    public string? VideoRuta { get; set; }

    public DateTime FechaReporte { get; set; } = DateTime.UtcNow;
    public DateTime? FechaResolucion { get; set; }
}