using EcoEnergia.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace EcoEnergia.Api.Tests
{
    // Sobe a API inteira em memória pros testes, trocando o Oracle por um banco InMemory.
    // Assim os testes rodam igual no PC e no GitHub Actions (que não acessa o Oracle da FIAP).
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        // Nome único por factory: cada classe de teste começa com o banco vazio
        private readonly string _nomeBanco = "TestesEcoEnergia_" + Guid.NewGuid();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            // Valores de JWT só pros testes (na API real eles ficam nos User Secrets)
            builder.UseSetting("Jwt:Key", "chave-de-teste-ecoenergia-com-mais-de-32-caracteres");
            builder.UseSetting("Jwt:Issuer", "EcoEnergia.Api");
            builder.UseSetting("Jwt:Audience", "EcoEnergia.Api");

            builder.ConfigureServices(services =>
            {
                // Remove o registro do AppDbContext com Oracle feito no Program.cs
                services.RemoveAll<DbContextOptions<AppDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
                services.RemoveAll<AppDbContext>();

                // Registra de novo usando o banco em memória
                services.AddDbContext<AppDbContext>(options =>
                    options.UseInMemoryDatabase(_nomeBanco));
            });
        }

        // Cria o banco em memória já com os dados do HasData (usuário admin da migration SeedAdmin)
        protected override IHost CreateHost(IHostBuilder builder)
        {
            var host = base.CreateHost(builder);
            using var scope = host.Services.CreateScope();
            scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
            return host;
        }
    }

    internal static class ServiceCollectionExtensions
    {
        public static void RemoveAll<T>(this IServiceCollection services)
        {
            foreach (var d in services.Where(s => s.ServiceType == typeof(T)).ToList())
                services.Remove(d);
        }
    }
}
