using Ardalis.Result;
using NewConsig.ApiAppServidor.Domain.Entities;

namespace NewConsig.ApiAppServidor.Application.Services.Interfaces
{
    public interface IRakingService
    {
        public Result<List<int>> BuscarNumerosParcelaDisponiveis(Guid uuidServico, string dbName, CancellationToken ct = default);
        public Result<List<RankingJuros>> BuscarRanking(Guid uuidServico, int numeroParcela, string dbName, CancellationToken ct = default);
    }
}
