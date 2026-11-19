using NewConsig.ApiAppServidor.Domain.Entities;

namespace NewConsig.ApiAppServidor.Domain.Repositories
{
    public interface IRankingRepository
    {
        public Task<List<int>> BuscarNumerosParcelaDisponiveisAsync(Guid uuidServico, string dbName, CancellationToken ct = default);

        public Task<List<RankingJuros>> BuscarRankingAsync(Guid uuidServico, int numeroParcela, string dbName, CancellationToken ct = default);

    }
}
