using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewConsig.ApiAppServidor.Api.Extensions;
using NewConsig.ApiAppServidor.Application.DTOs;
using NewConsig.ApiAppServidor.Application.Services.Interfaces;
using NewConsig.ApiAppServidor.Domain;
using System.Xml.Linq;

namespace NewConsig.ApiAppServidor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConsignacaoController : ControllerBase
{
    private readonly IConsignacaoService _service;

    public ConsignacaoController(IConsignacaoService service) => _service = service;
    [Authorize]
    [HttpGet("consignacoes")]
    public IActionResult GetConsignacoesServidorAsync(Guid idServidor, string dbName, CancellationToken ct)
    {
        dbName = CidadeMapper.ToDbName(dbName);

        return _service.GetConsignacoesServidorAsync(idServidor, dbName, ct).ToActionResult();
    }
    [Authorize]
    [HttpGet("consignacoesProposta")]
    public IActionResult GetConsignacoesPropostaServidorAsync(Guid idServidor, string dbName, CancellationToken ct)
    {
        dbName = CidadeMapper.ToDbName(dbName);

        return _service.GetConsignacoesPropostaServidorAsync(idServidor, dbName, ct).ToActionResult();
    }
    [Authorize]
    [HttpPost("aceiteProposta")]
    public async Task<IActionResult> AceitePropostaAsync([FromBody]AceitePropostaDto aceitePropostaDto, CancellationToken ct)
    {
        aceitePropostaDto.DbName = CidadeMapper.ToDbName(aceitePropostaDto.DbName);

        return (await _service.AceitePropostaAsync(aceitePropostaDto)).ToActionResult();
    }

}
