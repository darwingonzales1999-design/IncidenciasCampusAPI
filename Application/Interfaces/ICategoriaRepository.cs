using Domain.Entities;

namespace Application.Interfaces;

public interface ICategoriaRepository
{
    Task<IReadOnlyList<CategoriaIncidencia>> ObtenerTodasAsync(CancellationToken cancellationToken = default);
}