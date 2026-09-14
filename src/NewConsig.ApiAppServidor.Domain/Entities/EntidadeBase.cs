namespace NewConsig.ApiAppServidor.Domain.Entities
{
    public class EntidadeBase
    {
        public long Id { get; set; }
        public Guid Uuid { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.Now;
        public DateTime? DataAlteracao { get; set; }
        public bool Deletado { get; set; } = false;
    }
}
