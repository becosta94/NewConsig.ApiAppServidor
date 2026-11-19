using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NewConsig.ApiAppServidor.Domain.Entities;

namespace NewConsig.ApiAppServidor.Infrastructure.Mapping
{
    public class DispositivoPushMap : IEntityTypeConfiguration<DispositivoPush>
    {
        public void Configure(EntityTypeBuilder<DispositivoPush> entity)
        {
            entity.ToTable("DispositivoPush");
            entity.HasKey(e => e.Id);
            entity.Property(prop => prop.Id)
                    .ValueGeneratedOnAdd();
            entity.Property(prop => prop.Uuid)
                    .IsRequired(true)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("Uuid")
                    .HasDefaultValueSql("NEWID()")
                    .HasColumnType("uniqueidentifier");
            entity.Property(prop => prop.IdUsuario)
                    .IsRequired()
                    .HasColumnName("IdUsuario")
                    .HasColumnType("bigint");
            entity.Property(prop => prop.Cpf)
                    .IsRequired()
                    .HasColumnName("Cpf")
                    .HasColumnType("VARCHAR(11)");
            entity.Property(prop => prop.Token)
                    .IsRequired()
                    .HasColumnName("Token")
                    .HasColumnType("VARCHAR(200)");
            entity.Property(prop => prop.Plataforma)
                    .IsRequired(false)
                    .HasColumnName("Plataforma")
                    .HasColumnType("VARCHAR(20)");
            entity.Property(prop => prop.Ativo)
                    .IsRequired()
                    .HasColumnName("Ativo")
                    .HasColumnType("bit");
            entity.Property(prop => prop.DataUltimoRegistro)
                    .IsRequired()
                    .HasColumnName("DataUltimoRegistro")
                    .HasColumnType("datetime2");
            entity.HasIndex(x => x.Token).IsUnique();
        }
    }
}
