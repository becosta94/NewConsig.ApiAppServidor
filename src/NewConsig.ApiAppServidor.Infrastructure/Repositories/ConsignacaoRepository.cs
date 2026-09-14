using Microsoft.EntityFrameworkCore;
using NewConsig.ApiAppServidor.Domain.Entities;
using NewConsig.ApiAppServidor.Domain.Repositories;
using NewConsig.ApiAppServidor.Infrastructure.Data;

namespace NewConsig.ApiAppServidor.Infrastructure.Repositories
{
    public class ConsignacaoRepository : IConsignacaoRepository
    {
        private readonly IAppDbContextFactory _ctxFactory;

        public ConsignacaoRepository(IAppDbContextFactory ctxFactory)
        {
            _ctxFactory=ctxFactory;
        }

        public async Task<List<Consignacao>> GetConsignacoesServidorAsync(Guid servidorId, string dbName, CancellationToken ct = default)
        {
            using var ctx = _ctxFactory.CreateDbContext(dbName);
            return await ctx.Consignacao.AsNoTracking()?
                                    .Include(x => x.Servidor)
                                    .Include(x => x.ConsignacaoHistorico)
                                    .Include(x => x.Evento)
                                    .ThenInclude(x => x.Consignataria)
                                    .Include(x => x.Evento)
                                    .ThenInclude(x => x.Servico)
                                    .Where(x => x.Servidor.Uuid == servidorId && x.DataFinalizacao == DateTime.MinValue && !x.Deletado)
                                    .ToListAsync(ct);
        }

        public async Task<List<ConsignacaoProposta>> GetConsignacoesPropostaServidorAsync(Guid servidorId, string dbName, CancellationToken ct = default)
        {
            using var ctx = _ctxFactory.CreateDbContext(dbName);
            return await ctx.ConsignacaoProposta.AsNoTracking()?
                                    .Include(x => x.Servidor)
                                    .Include(x => x.Evento)
                                    .ThenInclude(x => x.Consignataria)
                                    .Include(x => x.Evento)
                                    .ThenInclude(x => x.Servico)
                                    .Where(x => x.Servidor.Uuid == servidorId && !x.AceiteServidor && !x.Indeferido && !x.Deferido && !x.Expirado && !x.Deletado)
                                    .ToListAsync(ct);
        }
        public async Task<ConsignacaoProposta> GetConsignacaoPropostaByIdAsync(long id, string dbName, CancellationToken ct = default)
        {
            using var ctx = _ctxFactory.CreateDbContext(dbName);
            return await ctx.ConsignacaoProposta.AsNoTracking()?
                                    .Include(x => x.Servidor)
                                    .ThenInclude(x => x.Usuario)
                                    .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
