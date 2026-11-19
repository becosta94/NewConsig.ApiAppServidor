using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewConsig.ApiAppServidor.Application.Services;
using NewConsig.ApiAppServidor.Application.Services.Interfaces;
using NewConsig.ApiAppServidor.Domain;
using NewConsig.ApiAppServidor.Domain.Entities;

namespace NewConsig.ApiAppServidor.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RankingController : ControllerBase
    {
        private readonly IRakingService _service;

        public RankingController(IRakingService service) => _service = service;

        [HttpGet]
        [Route("buscarnumerosparcelaranking")]
        [Authorize]
        public IActionResult BuscarNumerosParcela(Guid uuidServico, string dbName)
        {
            dbName = CidadeMapper.ToDbName(dbName);

            List<int> resultado = _service.BuscarNumerosParcelaDisponiveis(uuidServico, dbName);
            return Ok(resultado);
        }

        [HttpGet]
        [Route("buscarrankingjurosconsignataria")]
        [Authorize]
        public IActionResult BuscarRanking(Guid uuidServico, int numeroParcela, string dbName)
        {
            dbName = CidadeMapper.ToDbName(dbName);

            List<RankingJuros> resultado = _service.BuscarRanking(uuidServico, numeroParcela, dbName);

            return Ok(resultado);
        }
    }
}
