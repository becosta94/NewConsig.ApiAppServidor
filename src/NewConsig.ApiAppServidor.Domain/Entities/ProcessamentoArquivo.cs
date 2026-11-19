namespace NewConsig.ApiAppServidor.Domain.Entities
{
    public class ProcessamentoArquivo : EntidadeBase
    {
        public long IdTipoArquivo { get; set; }
        public long IdStatusProcessamento { get; set; }
        public int MesCompetencia { get; set; }
        public int AnoCompetencia { get; set; }
        public string? NomeArquivo { get; set; }
        public int TotalImportados { get; set; }
        public int TotalProcessados { get; set; }
        public int TotalRejeitados { get; set; }
        public int TotalAvisos { get; set; }
        public long? IdConsignataria { get; set; }
        public long? IdServico { get; set; }
    }
}
