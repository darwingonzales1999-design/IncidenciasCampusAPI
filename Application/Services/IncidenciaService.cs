using Application.DTOs;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public interface IIncidenciaService
{
    Task<ResultadoPaginado<IncidenciaDto>> ListarAsync(string? search, string? estado,
        string? prioridad, int? categoriaId, int page, int pageSize, CancellationToken ct = default);
    Task<IncidenciaDto> ObtenerAsync(int id, CancellationToken ct = default);
    Task<IncidenciaDto> CrearAsync(CrearIncidenciaDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int id, ActualizarIncidenciaDto dto, CancellationToken ct = default);
    Task EliminarAsync(int id, CancellationToken ct = default);
}

public class IncidenciaService(IIncidenciaRepository repo, IArchivoStorage storage) : IIncidenciaService
{
    public async Task<ResultadoPaginado<IncidenciaDto>> ListarAsync(string? search, string? estado,
        string? prioridad, int? categoriaId, int page, int pageSize, CancellationToken ct = default)
    {
        var (items, total) = await repo.ListarAsync(search, estado, prioridad, categoriaId, page, pageSize, ct);
        return new ResultadoPaginado<IncidenciaDto>(items.Select(ADto), total, page, pageSize);
    }

    public async Task<IncidenciaDto> ObtenerAsync(int id, CancellationToken ct = default)
    {
        var incidencia = await repo.ObtenerPorIdAsync(id, ct)
            ?? throw new NotFoundException($"No existe una incidencia con id {id}.");
        return ADto(incidencia);
    }

    public async Task<IncidenciaDto> CrearAsync(CrearIncidenciaDto dto, CancellationToken ct = default)
    {
        await ValidarReglasAsync(dto, null, ct);

        var incidencia = new Incidencia
        {
            Titulo = dto.Titulo.Trim(),
            Descripcion = dto.Descripcion.Trim(),
            CategoriaId = dto.CategoriaId,
            Edificio = dto.Edificio.Trim(),
            Aula = dto.Aula.Trim(),
            Prioridad = dto.Prioridad,
            ReportadoPor = dto.ReportadoPor.Trim(),
            Estado = "Abierta", // al crear siempre es Abierta
            FechaReporte = DateTime.UtcNow
        };

        await repo.AgregarAsync(incidencia, ct);
        return await ObtenerAsync(incidencia.Id, ct);
    }

    public async Task ActualizarAsync(int id, ActualizarIncidenciaDto dto, CancellationToken ct = default)
    {
        var incidencia = await repo.ObtenerPorIdAsync(id, ct)
            ?? throw new NotFoundException($"No existe una incidencia con id {id}.");

        await ValidarReglasAsync(dto, id, ct);

        incidencia.Titulo = dto.Titulo.Trim();
        incidencia.Descripcion = dto.Descripcion.Trim();
        incidencia.CategoriaId = dto.CategoriaId;
        incidencia.Edificio = dto.Edificio.Trim();
        incidencia.Aula = dto.Aula.Trim();
        incidencia.Prioridad = dto.Prioridad;
        incidencia.ReportadoPor = dto.ReportadoPor.Trim();

        // FechaResolucion: se llena al pasar a Resuelta y se limpia si se vuelve a abrir.
        if (dto.Estado == "Resuelta" && incidencia.Estado != "Resuelta")
            incidencia.FechaResolucion = DateTime.UtcNow;
        else if (dto.Estado != "Resuelta")
            incidencia.FechaResolucion = null;
        incidencia.Estado = dto.Estado;

        await repo.ActualizarAsync(incidencia, ct);
    }

    public async Task EliminarAsync(int id, CancellationToken ct = default)
    {
        var incidencia = await repo.ObtenerPorIdAsync(id, ct)
            ?? throw new NotFoundException($"No existe una incidencia con id {id}.");

        var fotoRuta = incidencia.FotoRuta;
        var videoRuta = incidencia.VideoRuta;

        await repo.EliminarAsync(incidencia, ct);

        storage.Eliminar(fotoRuta);
        storage.Eliminar(videoRuta);
    }

    private async Task ValidarReglasAsync(CrearIncidenciaDto dto, int? excluirId, CancellationToken ct)
    {
        if (!await repo.ExisteCategoriaAsync(dto.CategoriaId, ct))
            throw new ValidacionException($"La categoría {dto.CategoriaId} no existe.");

        if (await repo.ExisteDuplicadaAsync(dto.Titulo.Trim(), dto.CategoriaId,
                dto.Edificio.Trim(), dto.Aula.Trim(), excluirId, ct))
            throw new ConflictException(
                "Ya existe una incidencia con ese título, categoría, edificio y aula.");
    }

    private static IncidenciaDto ADto(Incidencia i) => new(
        i.Id, i.Titulo, i.Descripcion, i.CategoriaId, i.Categoria?.Nombre,
        i.Edificio, i.Aula, i.Prioridad, i.Estado, i.ReportadoPor,
        i.FechaReporte, i.FechaResolucion);
}