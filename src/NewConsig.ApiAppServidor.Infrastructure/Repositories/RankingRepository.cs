using Microsoft.EntityFrameworkCore;
using NewConsig.ApiAppServidor.Domain.Entities;
using NewConsig.ApiAppServidor.Domain.Repositories;
using NewConsig.ApiAppServidor.Infrastructure.Data;

namespace NewConsig.ApiAppServidor.Infrastructure.Repositories
{
    public class RankingRepository : IRankingRepository
    {
        private readonly IAppDbContextFactory _ctxFactory;

        public RankingRepository(IAppDbContextFactory ctxFactory)
        {
            _ctxFactory = ctxFactory;
        }

        public async Task<List<int>> BuscarNumerosParcelaDisponiveisAsync(Guid uuidServico, string dbName, CancellationToken ct = default)
        {
            using var ctx = _ctxFactory.CreateDbContext(dbName);
            var servico = await ctx.Servico.AsNoTracking()
                                    .FirstOrDefaultAsync(x => x.Uuid == uuidServico && !x.Deletado, ct);

            var processamento = await ctx.ProcessamentoArquivo.AsNoTracking()
                                                .Where(p => p.IdTipoArquivo == 9
                                                            && p.IdServico == servico.Id
                                                            && p.IdStatusProcessamento == 4)
                                                .GroupBy(p => p.IdConsignataria)
                                                .Select(g => g.OrderByDescending(p => p.AnoCompetencia).ThenByDescending(p => p.MesCompetencia).First())
                                                .ToListAsync(ct);

            var idsProcessamento = processamento.Select(p => p.Id).ToHashSet();

            return await ctx.ArquivoTabelaJurosConsignataria.AsNoTracking()
                                .Where(l => idsProcessamento.Contains(l.IdProcessamentoArquivo))
                                .Select(l => l.NumeroParcela)
                                .Distinct()
                                .OrderBy(n => n)
                                .ToListAsync(ct) ?? new List<int>();
        }

        public async Task<List<RankingJuros>> BuscarRankingAsync(Guid uuidServico, int numeroParcela, string dbName, CancellationToken ct = default)
        {
            using var ctx = _ctxFactory.CreateDbContext(dbName);
            var servico = await ctx.Servico.AsNoTracking()
                                    .FirstOrDefaultAsync(x => x.Uuid == uuidServico && !x.Deletado, ct);

            var processamento = await ctx.ProcessamentoArquivo.AsNoTracking()
                                                .Where(p => p.IdTipoArquivo == 9
                                                            && p.IdServico == servico.Id
                                                            && p.IdStatusProcessamento == 4)
                                                .GroupBy(p => p.IdConsignataria)
                                                .Select(g => g.OrderByDescending(p => p.AnoCompetencia).ThenByDescending(p => p.MesCompetencia).First())
                                                .ToListAsync(ct);

            var idsProcessamento = processamento.Select(p => p.Id).ToHashSet();

            var linhas = await ctx.ArquivoTabelaJurosConsignataria.AsNoTracking()
                            .Where(l => idsProcessamento.Contains(l.IdProcessamentoArquivo) && l.NumeroParcela == numeroParcela)
                            .ToListAsync(ct) ?? new List<ArquivoTabelaJurosConsignataria>();

            if (linhas.Count == 0)
                return new List<RankingJuros>();

            var consignatarias = await ctx.Consignataria.AsNoTracking().ToListAsync(ct) ?? new List<Consignataria>();

            if (linhas.Count == 0)
                return new List<RankingJuros>();

            var ranking = linhas
                            .Join(processamento,
                                  linha => linha.IdProcessamentoArquivo,
                                  proc => proc.Id,
                                  (linha, proc) => new RankingJuros
                                  {
                                      NomeConsignataria = consignatarias.FirstOrDefault(c => c.Id == proc.IdConsignataria)?.Nome,
                                      NumeroParcela = linha.NumeroParcela,
                                      ValorCet = linha.ValorCet
                                  })
                            .OrderBy(x => x.ValorCet)
                            .ToList();

            for (int i = 0; i < ranking.Count; i++)
                ranking[i].Posicao = i + 1;


            return ranking;
        }
    }
}
