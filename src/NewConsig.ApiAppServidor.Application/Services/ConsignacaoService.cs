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

                if (aceitePropostaDto.PropostaId == string.Empty)
                    return Result.Error("Proposta não informada.");
                var porta = Enum.Parse(typeof(ConvenioEnum), aceitePropostaDto.DbName);
                var consignacaoProposta = _repo.GetConsignacaoPropostaByIdAsync(long.Parse(aceitePropostaDto.PropostaId), aceitePropostaDto.DbName).Result;
                var usuario = _repoUsuario.BuscarUsuario(consignacaoProposta.Servidor.Cpf, aceitePropostaDto.DbName, ct).Result;
                var url = $"http://localhost:{(int)porta}/ConsignacaoProposta/aceiteservidor?uuidConsignacaoProposta={consignacaoProposta.Uuid}&senhaServidor={aceitePropostaDto.Senha}&idUsuarioCadastrante={usuario.Id}";
                var jwt = _tokenServico.GerarToken(usuario).Token;
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwt);
                var response = await _httpClient.PutAsync(url, null);

                if (response.IsSuccessStatusCode)
                    return Result.Success();
                else
                    return Result.Error($"Erro: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return Result.Error("Erro, favor contatar a administração.");
            }
        }
    }
}
