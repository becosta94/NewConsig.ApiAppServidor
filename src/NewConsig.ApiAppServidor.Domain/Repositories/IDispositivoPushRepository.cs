namespace NewConsig.ApiAppServidor.Domain.Repositories;

public interface IDispositivoPushRepository
{
    /// <summary>Grava ou reativa o token para o usuário. Retorna false se o usuário não existe nesse banco.</summary>
    Task<bool> RegistrarAsync(Guid uuidUsuario, string token, string? plataforma, string dbName, CancellationToken ct = default);
    /// <summary>Desativa o token, se ele pertencer ao usuário (usado no logout).</summary>
    Task DesativarAsync(Guid uuidUsuario, string token, string dbName, CancellationToken ct = default);
}
