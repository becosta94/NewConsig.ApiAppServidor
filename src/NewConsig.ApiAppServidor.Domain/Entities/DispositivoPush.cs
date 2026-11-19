namespace NewConsig.ApiAppServidor.Domain.Entities;

/// <summary>Aparelho do app registrado para receber push do Expo. A tabela é criada pela migração do NewConsig.</summary>
public class DispositivoPush : EntidadeBase
{
    public long IdUsuario { get; set; }
    public string Cpf { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string? Plataforma { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime DataUltimoRegistro { get; set; }
}
