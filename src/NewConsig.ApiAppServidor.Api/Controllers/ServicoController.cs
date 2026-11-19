using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewConsig.ApiAppServidor.Api.Models;
using NewConsig.ApiAppServidor.Domain;
using NewConsig.ApiAppServidor.Infrastructure.Data;

namespace NewConsig.ApiAppServidor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicoController : ControllerBase
{
    private readonly IAppDbContextFactory _dbFactory;

    public ServicoController(IAppDbContextFactory dbFactory) => _dbFactory = dbFactory;

    [HttpGet("servicos")]
    [Authorize]
    public async Task<IActionResult> GetAll(string dbName, CancellationToken ct)
    {
        dbName = CidadeMapper.ToDbName(dbName);

        using var ctx = _dbFactory.CreateDbContext(dbName);

        var lista = await ctx.Servico
            .AsNoTracking()
            .Select(s => new {
                s.Uuid,
                s.Nome,
                s.FatorCalculo,
                s.Ativo
            })
            .ToListAsync(ct);

        return new OkObjectResult(ApiResponse<object>.Ok(lista));
    }
}
