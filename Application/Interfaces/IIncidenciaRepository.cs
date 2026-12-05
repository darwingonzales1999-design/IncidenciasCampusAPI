using Domain.Entities;

namespace Application.Interfaces;

public interface IIncidenciaRepository
{
    Task<(IReadOnlyList<Incidencia> Items, int Total)> ListarAsync(
        string? search, string? estado, string? prioridad, int? categoriaId,
        int page, int pageSize, CancellationToken cancellationToken = default);

    Task<Incidencia?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExisteCategoriaAsync(int categoriaId, CancellationToken cancellationToken = default);
    Task<bool> ExisteDuplicadaAsync(string titulo, int categoriaId, string edificio, string aula,
        int? excluirId, CancellationToken cancellationToken = default);

    Task AgregarAsync(Incidencia incidencia, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Incidencia incidencia, CancellationToken cancellationToken = default);
    Task EliminarAsync(Incidencia incidencia, CancellationToken cancellationToken = default);
}