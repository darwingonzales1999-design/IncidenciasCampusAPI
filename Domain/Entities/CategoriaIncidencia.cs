namespace Domain.Entities;

public class CategoriaIncidencia
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    // Una categoría tiene muchas incidencias
    public ICollection<Incidencia> Incidencias { get; set; } = new List<Incidencia>();
}