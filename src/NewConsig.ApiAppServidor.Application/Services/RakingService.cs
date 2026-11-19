using Ardalis.Result;
using NewConsig.ApiAppServidor.Application.Services.Interfaces;
using NewConsig.ApiAppServidor.Domain.Entities;
using NewConsig.ApiAppServidor.Domain.Repositories;

namespace NewConsig.ApiAppServidor.Application.Services
{
    public class RakingService : IRakingService
    {
            
        private readonly IRankingRepository _repo;


        public RakingService(IRankingRepository repo)
        {
            _repo = repo;
        }
        public Result<List<int>> BuscarNumerosParcelaDisponiveis(Guid uuidServico, string dbName, CancellationToken ct = default)
        {
            var parcelas = _repo.BuscarNumerosParcelaDisponiveisAsync(uuidServico, dbName, ct).Result;
            if (parcelas == null || parcelas.Count == 0)
                return Result.NotFound("Não foi possível encontrar as parcelas.");
            else
                return Result.Success(parcelas);
        }
        public Result<List<RankingJuros>> BuscarRanking(Guid uuidServico, int numeroParcela, string dbName, CancellationToken ct = default)
        {
            var consignacoesProposta = _repo.BuscarRankingAsync(uuidServico, numeroParcela, dbName, ct).Result;
            if (consignacoesProposta == null || consignacoesProposta.Count == 0)
                return Result.NotFound("Servidor não tem propostas.");
            else
                return Result.Success(consignacoesProposta);
        }

    }
}
