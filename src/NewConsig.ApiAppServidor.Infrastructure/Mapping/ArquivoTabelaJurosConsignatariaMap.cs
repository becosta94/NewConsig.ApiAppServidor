using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NewConsig.ApiAppServidor.Domain.Entities;

namespace NewConsig.ApiAppServidor.Infrastructure.Mapping
{
    public class ArquivoTabelaJurosConsignatariaMap : IEntityTypeConfiguration<ArquivoTabelaJurosConsignataria>
    {
        public void Configure(EntityTypeBuilder<ArquivoTabelaJurosConsignataria> entity)
        {
            entity.ToTable("ArquivoTabelaJurosConsignataria");
            entity.HasKey(e => e.Id);
            entity.Property(prop => prop.Id)
                    .ValueGeneratedOnAdd();
            entity.Property(prop => prop.Uuid)
                    .IsRequired(true)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("Uuid")
                    .HasDefaultValueSql("NEWID()")
                    .HasColumnType("uniqueidentifier");
            entity.Property(prop => prop.IdProcessamentoArquivo)
                    .IsRequired()
                    .HasColumnName("IdProcessamentoArquivo")
                    .HasColumnType("bigint");
            entity.Property(prop => prop.NumeroParcela)
                    .IsRequired()
                    .HasColumnName("NumeroParcela")
                    .HasColumnType("INT");
            entity.Property(prop => prop.ValorCet)
                    .IsRequired()
                    .HasColumnName("ValorCet")
                    .HasColumnType("DECIMAL(18,6)");
            entity.Property(prop => prop.ValorCoeficiente)
                    .IsRequired()
                    .HasColumnName("ValorCoeficiente")
                    .HasColumnType("DECIMAL(18,6)");
            entity.Property(prop => prop.ValorTaxaJuros)
                    .IsRequired()
                    .HasColumnName("ValorTaxaJuros")
                    .HasColumnType("DECIMAL(18,6)");
            entity.Property(prop => prop.Erro)
                    .IsRequired(false)
                    .HasColumnName("Erro")
                    .HasColumnType("VARCHAR(MAX)");
        }
    }
}
