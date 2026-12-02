using Ardalis.Result;
using NewConsig.ApiAppServidor.Application.DTOs;
using NewConsig.ApiAppServidor.Application.Services.Interfaces;
using NewConsig.ApiAppServidor.Domain.Entities;
using NewConsig.ApiAppServidor.Domain.Repositories;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Xml.Linq;

namespace NewConsig.ApiAppServidor.Application.Services
{

    public class ConsignacaoService : IConsignacaoService
    {
        private readonly IConsignacaoRepository _repo;
        private readonly HttpClient _httpClient;
        private readonly ITokenServico _tokenServico;
        private readonly IUsuarioRepository _repoUsuario;


        public ConsignacaoService(IConsignacaoRepository repo, HttpClient httpClient, ITokenServico tokenServico, IUsuarioRepository repoUsuario)
        {
            _repo=repo;
            _httpClient=httpClient;
            _tokenServico=tokenServico;
            _repoUsuario=repoUsuario;
        }

        public Result<List<Consignacao>> GetConsignacoesServidorAsync(Guid servidorId, string dbName, CancellationToken ct = default)
        {
            var consignacoes = _repo.GetConsignacoesServidorAsync(servidorId, dbName, ct).Result;
            if (consignacoes == null || consignacoes.Count == 0)
                return Result.NotFound("Servidor não tem consignações.");
            else
            {
                foreach (var item in consignacoes)
                {
                    if (item.ConsignacaoHistorico != null && item.ConsignacaoHistorico.Count != 0)
                    {
                        var parcelaMaxima = item.ConsignacaoHistorico.Max(x => x.NumeroParcelaPaga);
                        item.ConsignacaoHistorico.RemoveAll(x => x.NumeroParcelaPaga < parcelaMaxima);
                    }
                }
                return Result.Success(consignacoes);
            }
        }

        public Result<List<ConsignacaoProposta>> GetConsignacoesPropostaServidorAsync(Guid servidorId, string dbName, CancellationToken ct = default)
        {
            var consignacoesProposta = _repo.GetConsignacoesPropostaServidorAsync(servidorId, dbName, ct).Result;
            if (consignacoesProposta == null || consignacoesProposta.Count == 0)
                return Result.NotFound("Servidor não tem propostas.");
            else
                return Result.Success(consignacoesProposta);
        }

        public async Task<Result> AceitePropostaAsync(AceitePropostaDto aceitePropostaDto, CancellationToken ct = default)
        {
            try
            {
                if (string.IsNullOrEmpty(aceitePropostaDto.Senha))
                    return Result.Error("Senha não informada.");

                if (string.IsNullOrWhiteSpace(aceitePropostaDto.PropostaId) || !long.TryParse(aceitePropostaDto.PropostaId, out var propostaId))
                    return Result.Error("Proposta não informada.");

                if (!Enum.TryParse<ConvenioEnum>(aceitePropostaDto.DbName, out var porta))
                    return Result.Error($"Convênio '{aceitePropostaDto.DbName}' não configurado para aceite pelo app.");

                var consignacaoProposta = await _repo.GetConsignacaoPropostaByIdAsync(propostaId, aceitePropostaDto.DbName, ct);
                if (consignacaoProposta?.Servidor == null)
                    return Result.Error("Proposta não encontrada.");

                var usuario = await _repoUsuario.BuscarUsuario(consignacaoProposta.Servidor.Cpf, aceitePropostaDto.DbName, ct);
                if (usuario == null)
                    return Result.Error("Usuário do servidor não encontrado.");

                var url = $"http://localhost:{(int)porta}/ConsignacaoProposta/aceiteservidor" +
                          $"?uuidConsignacaoProposta={consignacaoProposta.Uuid}" +
                          $"&senhaServidor={Uri.EscapeDataString(aceitePropostaDto.Senha)}" +
                          $"&idUsuarioCadastrante={usuario.Id}";
                var jwt = _tokenServico.GerarToken(usuario).Token;

                using var request = new HttpRequestMessage(HttpMethod.Put, url);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwt);
                using var response = await _httpClient.SendAsync(request, ct);

                if (response.IsSuccessStatusCode)
                    return Result.Success();

                // Repassa a mensagem do backend (ex.: "Senha servidor incorreta.") em vez de só o status.
                var corpo = (await response.Content.ReadAsStringAsync(ct))?.Trim().Trim('"');
                return Result.Error(string.IsNullOrWhiteSpace(corpo) ? $"Erro: {response.StatusCode}" : corpo);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[AceitePropostaAsync] {ex}");
                return Result.Error("Erro, favor contatar a administração.");
            }
        }
    }
}
