using Ardalis.Result;
using NewConsig.ApiAppServidor.Application.DTOs;
using NewConsig.ApiAppServidor.Application.Services.Interfaces;
using NewConsig.ApiAppServidor.Domain.Repositories;

namespace NewConsig.ApiAppServidor.Application.Services;

public class DispositivoPushService : IDispositivoPushService
{
    private static readonly string[] PlataformasValidas = ["ios", "android"];
    private readonly IDispositivoPushRepository _repo;

    public DispositivoPushService(IDispositivoPushRepository repo) => _repo = repo;

    public async Task<Result> RegistrarAsync(Guid uuidUsuario, DispositivoPushDto dto, CancellationToken ct = default)
    {
        string? erro = Validar(uuidUsuario, dto);
        if (erro != null)
            return Result.Invalid(new ValidationError(erro));

        string? plataforma = string.IsNullOrWhiteSpace(dto.Plataforma) ? null : dto.Plataforma.Trim().ToLowerInvariant();
        if (plataforma != null && !PlataformasValidas.Contains(plataforma))
            plataforma = null;

        bool registrado = await _repo.RegistrarAsync(uuidUsuario, dto.Token.Trim(), plataforma, dto.DbName, ct);
        return registrado ? Result.SuccessWithMessage("Dispositivo registrado.") : Result.Unauthorized();
    }

    public async Task<Result> DesativarAsync(Guid uuidUsuario, DispositivoPushDto dto, CancellationToken ct = default)
    {
        string? erro = Validar(uuidUsuario, dto);
        if (erro != null)
            return Result.Invalid(new ValidationError(erro));

        await _repo.DesativarAsync(uuidUsuario, dto.Token.Trim(), dto.DbName, ct);
        return Result.SuccessWithMessage("Dispositivo desativado.");
    }

    private static string? Validar(Guid uuidUsuario, DispositivoPushDto dto)
    {
        if (uuidUsuario == Guid.Empty)
            return "Usuário não identificado.";
        if (string.IsNullOrWhiteSpace(dto.DbName))
            return "Cidade não informada.";
        string token = dto.Token?.Trim() ?? string.Empty;
        bool formatoExpo = (token.StartsWith("ExponentPushToken[") || token.StartsWith("ExpoPushToken[")) && token.EndsWith("]");
        if (!formatoExpo || token.Length > 200)
            return "Token de push inválido.";
        return null;
    }
}
