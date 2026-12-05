using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController(ICategoriaRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var categorias = await repository.ObtenerTodasAsync(cancellationToken);
        return Ok(categorias.Select(c => new { c.Id, c.Nombre }));
    }
}