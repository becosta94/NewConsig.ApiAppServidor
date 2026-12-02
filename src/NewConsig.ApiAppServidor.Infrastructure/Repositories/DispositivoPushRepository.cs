using Microsoft.EntityFrameworkCore;
using NewConsig.ApiAppServidor.Domain.Entities;
using NewConsig.ApiAppServidor.Domain.Repositories;
using NewConsig.ApiAppServidor.Infrastructure.Data;

namespace NewConsig.ApiAppServidor.Infrastructure.Repositories;

public class DispositivoPushRepository : IDispositivoPushRepository
{
    private readonly IAppDbContextFactory _ctxFactory;

    public DispositivoPushRepository(IAppDbContextFactory ctxFactory) => _ctxFactory = ctxFactory;

    public async Task<bool> RegistrarAsync(Guid uuidUsuario, string token, string? plataforma, string dbName, CancellationToken ct = default)
    {
        using var ctx = _ctxFactory.CreateDbContext(dbName);
        var usuario = await ctx.Usuario.AsNoTracking()
                                .FirstOrDefaultAsync(x => x.Uuid == uuidUsuario && !x.Deletado, ct);
        if (usuario == null || string.IsNullOrWhiteSpace(usuario.Cpf))
            return false;

        // O token identifica o aparelho: se outra pessoa logar no mesmo celular, ele passa a ser dela.
        var dispositivo = await ctx.Set<DispositivoPush>().FirstOrDefaultAsync(x => x.Token == token, ct);
        if (dispositivo == null)
        {
            dispositivo = new DispositivoPush { Uuid = Guid.NewGuid(), Token = token };
            ctx.Set<DispositivoPush>().Add(dispositivo);
        }
        else
        {
            dispositivo.DataAlteracao = DateTime.Now;
        }
        dispositivo.IdUsuario = usuario.Id;
        dispositivo.Cpf = usuario.Cpf;
        dispositivo.Plataforma = plataforma;
        dispositivo.Ativo = true;
        dispositivo.Deletado = false;
        dispositivo.DataUltimoRegistro = DateTime.Now;
        await ctx.SaveChangesAsync(ct);
        return true;
    }

    public async Task DesativarAsync(Guid uuidUsuario, string token, string dbName, CancellationToken ct = default)
    {
        using var ctx = _ctxFactory.CreateDbContext(dbName);
        var usuario = await ctx.Usuario.AsNoTracking()
                                .FirstOrDefaultAsync(x => x.Uuid == uuidUsuario && !x.Deletado, ct); 
        if (usuario == null)
            return;
        var dispositivo = await ctx.Set<DispositivoPush>()
                                .FirstOrDefaultAsync(x => x.Token == token && x.IdUsuario == usuario.Id, ct);
        if (dispositivo == null || !dispositivo.Ativo)
            return;
        dispositivo.Ativo = false;
        dispositivo.DataAlteracao = DateTime.Now;
        await ctx.SaveChangesAsync(ct);
    }
}
