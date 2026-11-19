namespace NewConsig.ApiAppServidor.Domain.Entities
{
    public class RankingJuros
    {
        public string? NomeConsignataria { get; set; }
        public int NumeroParcela { get; set; }
        public decimal ValorCet { get; set; }
        public int Posicao { get; set; }
    }
}
