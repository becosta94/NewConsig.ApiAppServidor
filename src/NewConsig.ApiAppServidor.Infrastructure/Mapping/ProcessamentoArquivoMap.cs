using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NewConsig.ApiAppServidor.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewConsig.ApiAppServidor.Infrastructure.Mapping
{
    public class ProcessamentoArquivoMap : IEntityTypeConfiguration<ProcessamentoArquivo>
    {
        public void Configure(EntityTypeBuilder<ProcessamentoArquivo> entity)
        {
            entity.ToTable("ProcessamentoArquivo");
            entity.HasKey(e => e.Id);
            entity.Property(prop => prop.Id)
                    .ValueGeneratedOnAdd();
            entity.Property(prop => prop.Uuid)
                    .IsRequired(true)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("Uuid")
                    .HasDefaultValueSql("NEWID()")
                    .HasColumnType("uniqueidentifier");
            entity.Property(prop => prop.IdTipoArquivo)
                    .IsRequired()
                    .HasColumnName("IdTipoArquivo")
                    .HasColumnType("bigint");
            entity.Property(prop => prop.IdStatusProcessamento)
                    .IsRequired()
                    .HasColumnName("IdTipoStatusProcessamento")
                    .HasColumnType("bigint");
            entity.Property(prop => prop.MesCompetencia)
                    .IsRequired()
                    .HasColumnName("MesCompetencia")
                    .HasColumnType("int");
            entity.Property(prop => prop.AnoCompetencia)
                    .IsRequired()
                    .HasColumnName("AnoCompetencia")
                    .HasColumnType("int");
            entity.Property(prop => prop.TotalImportados)
                    .HasColumnName("TotalImportados")
                    .HasColumnType("int");
            entity.Property(prop => prop.TotalProcessados)
                    .HasColumnName("TotalProcessados")
                    .HasColumnType("int");
            entity.Property(prop => prop.TotalRejeitados)
                    .HasColumnName("TotalRejeitados")
                    .HasColumnType("int");
            entity.Property(prop => prop.TotalAvisos)
                    .HasColumnName("TotalAvisos")
                    .HasColumnType("int");
            entity.Property(prop => prop.IdConsignataria)
                    .IsRequired(false)
                    .HasColumnName("IdConsignataria")
                    .HasColumnType("bigint");
            entity.Property(prop => prop.IdServico)
                    .IsRequired(false)
                    .HasColumnName("IdServico")
                    .HasColumnType("bigint");
        }
    }
}
