using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewConsig.ApiAppServidor.Api.Extensions;
using NewConsig.ApiAppServidor.Application.DTOs;
using NewConsig.ApiAppServidor.Application.Services.Interfaces;
using NewConsig.ApiAppServidor.Domain;
using System.Security.Claims;

namespace NewConsig.ApiAppServidor.Api.Controllers;

[ApiController]
//[Authorize]
[Route("api/[controller]")]
public class DispositivoController : ControllerBase
{
    private readonly IDispositivoPushService _service;

    public DispositivoController(IDispositivoPushService service) => _service = service;

    /// <summary>
    /// O app chama depois do login e sempre que o token do Expo mudar. O usuário (e portanto o CPF)
    /// vem do JWT, nunca do corpo, para ninguém registrar um aparelho no CPF de outra pessoa.
    /// </summary>
    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar([FromBody] DispositivoPushDto dto, CancellationToken ct)
    {
        dto.DbName = CidadeMapper.ToDbName(dto.DbName);
        return (await _service.RegistrarAsync(UuidUsuarioLogado(), dto, ct)).ToActionResult();
    }

    /// <summary>O app chama no logout para o aparelho parar de receber notificações desse usuário.</summary>
    [HttpPost("desativar")]
    public async Task<IActionResult> Desativar([FromBody] DispositivoPushDto dto, CancellationToken ct)
    {
        dto.DbName = CidadeMapper.ToDbName(dto.DbName);
        return (await _service.DesativarAsync(UuidUsuarioLogado(), dto, ct)).ToActionResult();
    }

    private Guid UuidUsuarioLogado() =>
        Guid.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var uuid) ? uuid : Guid.Empty;
}
