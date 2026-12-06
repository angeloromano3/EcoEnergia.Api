using EcoEnergia.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoEnergia.Api.Data
{
    // Classe que liga os Models ao banco (herda de DbContext do Entity Framework)
    public class AppDbContext : DbContext
    {
        // Recebe as configurações do banco (connection string) pelo Program.cs
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Cada DbSet vira uma tabela no banco
        public DbSet<Unidade> Unidades { get; set; }
        public DbSet<Dispositivo> Dispositivos { get; set; }
        public DbSet<ConsumoDiario> Consumos { get; set; }
        public DbSet<MetaEnergia> Metas { get; set; }
        public DbSet<AlertaIncidente> Alertas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        // Usuário de teste criado pela migration SeedAdmin (HasData).
        // O hash BCrypt é fixo de propósito: se fosse gerado aqui, mudaria a cada
        // Add-Migration e o EF criaria migrations "fantasma". Senha de teste: Admin@123
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>().HasData(new Usuario
            {
                NomeUsuario = "admin",
                SenhaHash = "$2b$11$DOthS0l6sSz2w6Bjjnb5HuchKsve2P31MGtNnRCKSXotgElwdaQuy",
                Ativo = "S"
            });
        }
    }
}