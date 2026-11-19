using Ardalis.Result;
using NewConsig.ApiAppServidor.Application.DTOs;

namespace NewConsig.ApiAppServidor.Application.Services.Interfaces;

public interface IDispositivoPushService
{
    Task<Result> RegistrarAsync(Guid uuidUsuario, DispositivoPushDto dto, CancellationToken ct = default);
    Task<Result> DesativarAsync(Guid uuidUsuario, DispositivoPushDto dto, CancellationToken ct = default);
}
