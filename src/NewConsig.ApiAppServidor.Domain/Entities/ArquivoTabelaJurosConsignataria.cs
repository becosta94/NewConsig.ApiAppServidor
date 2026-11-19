namespace NewConsig.ApiAppServidor.Domain.Entities
{
    public class ArquivoTabelaJurosConsignataria : EntidadeBase
    {
        public long IdProcessamentoArquivo { get; set; }
        public int NumeroParcela { get; set; }
        public decimal ValorCet { get; set; }
        public decimal ValorCoeficiente { get; set; }
        public decimal ValorTaxaJuros { get; set; }
        public string? Erro { get; set; }
    }
}
