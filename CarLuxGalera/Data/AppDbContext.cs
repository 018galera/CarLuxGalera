using System.Data.Entity;
using System.Data.Entity.ModelConfiguration;
using CarLuxGalera.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarLuxGalera.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=CarLuxGaleraConnection")
        {
            // Configuração mais simples
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;
        }

        public DbSet<Veiculo> Veiculos { get; set; }
        public DbSet<VeiculoImagem> VeiculoImagens { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Configurar chaves primárias
            modelBuilder.Entity<Veiculo>().HasKey(v => v.Id);
            modelBuilder.Entity<VeiculoImagem>().HasKey(vi => vi.Id);

            // Configurar auto-incremento
            modelBuilder.Entity<Veiculo>()
                .Property(v => v.Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            modelBuilder.Entity<VeiculoImagem>()
                .Property(vi => vi.Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            // Configurar relacionamentos
            modelBuilder.Entity<VeiculoImagem>()
                .HasRequired(vi => vi.Veiculo)
                .WithMany(v => v.Imagens)
                .HasForeignKey(vi => vi.VeiculoId)
                .WillCascadeOnDelete(true);

            // Configurar campos obrigatórios
            modelBuilder.Entity<Veiculo>()
                .Property(v => v.Marca)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Veiculo>()
                .Property(v => v.Modelo)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Veiculo>()
                .Property(v => v.Ano)
                .IsRequired();

            modelBuilder.Entity<Veiculo>()
                .Property(v => v.Cor)
                .IsRequired()
                .HasMaxLength(30);

            modelBuilder.Entity<Veiculo>()
                .Property(v => v.Placa)
                .IsRequired()
                .HasMaxLength(10);

            modelBuilder.Entity<Veiculo>()
                .Property(v => v.Motor)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Veiculo>()
                .Property(v => v.Cambio)
                .IsRequired()
                .HasMaxLength(30);

            modelBuilder.Entity<Veiculo>()
                .Property(v => v.Combustivel)
                .IsRequired()
                .HasMaxLength(20);

            modelBuilder.Entity<Veiculo>()
                .Property(v => v.PrecoVenda)
                .IsRequired();

            modelBuilder.Entity<Veiculo>()
                .Property(v => v.Status)
                .IsRequired()
                .HasMaxLength(20);

            // Campos opcionais
            modelBuilder.Entity<Veiculo>()
                .Property(v => v.Chassi)
                .IsOptional()
                .HasMaxLength(50);

            modelBuilder.Entity<Veiculo>()
                .Property(v => v.Opcionais)
                .IsOptional()
                .HasMaxLength(500);

            modelBuilder.Entity<Veiculo>()
                .Property(v => v.Observacoes)
                .IsOptional()
                .HasMaxLength(1000);

            modelBuilder.Entity<Veiculo>()
                .Property(v => v.PrecoCusto)
                .IsOptional();

            modelBuilder.Entity<Veiculo>()
                .Property(v => v.Km)
                .IsOptional();

            // Configurações para VeiculoImagem
            modelBuilder.Entity<VeiculoImagem>()
                .Property(vi => vi.NomeArquivo)
                .IsRequired()
                .HasMaxLength(255);

            modelBuilder.Entity<VeiculoImagem>()
                .Property(vi => vi.DadosImagem)
                .IsRequired();

            base.OnModelCreating(modelBuilder);
        }
    }
}