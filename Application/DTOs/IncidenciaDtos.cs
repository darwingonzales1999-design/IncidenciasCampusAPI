using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class CrearIncidenciaDto
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(100, ErrorMessage = "El título no puede superar 100 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "La descripción debe tener entre 10 y 1000 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una categoría válida.")]
    public int CategoriaId { get; set; }

    [Required(ErrorMessage = "El edificio es obligatorio.")]
    [StringLength(50, ErrorMessage = "El edificio no puede superar 50 caracteres.")]
    public string Edificio { get; set; } = string.Empty;

    [Required(ErrorMessage = "El aula es obligatoria.")]
    [StringLength(50, ErrorMessage = "El aula no puede superar 50 caracteres.")]
    public string Aula { get; set; } = string.Empty;

    [Required(ErrorMessage = "La prioridad es obligatoria.")]
    [RegularExpression("^(Baja|Media|Alta)$", ErrorMessage = "La prioridad debe ser Baja, Media o Alta.")]
    public string Prioridad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Indique quién reporta la incidencia.")]
    [StringLength(100, ErrorMessage = "El nombre de quien reporta no puede superar 100 caracteres.")]
    public string ReportadoPor { get; set; } = string.Empty;
}

public class ActualizarIncidenciaDto : CrearIncidenciaDto
{
    [Required(ErrorMessage = "El estado es obligatorio.")]
    [RegularExpression("^(Abierta|EnProceso|Resuelta)$",
        ErrorMessage = "El estado debe ser Abierta, EnProceso o Resuelta.")]
    public string Estado { get; set; } = string.Empty;
}

public record IncidenciaDto(
    int Id, string Titulo, string Descripcion, int CategoriaId, string? CategoriaNombre,
    string Edificio, string Aula, string Prioridad, string Estado, string ReportadoPor,
    DateTime FechaReporte, DateTime? FechaResolucion);

public record ResultadoPaginado<T>(IEnumerable<T> Items, int Total, int Page, int PageSize);