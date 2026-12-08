using System.Net.Http.Json;
using EcoEnergia.Api.ViewModels;

namespace EcoEnergia.Api.Tests.Controllers
{
    public class IndicadoresControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public IndicadoresControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Get_IndicadoresDaUnidade_DeveRetornar200()
        {
            // Cadastrar unidade exige token (Parte 4): faz login antes
            await TestHelpers.AutenticarAsync(_client);

            // Indicadores precisam de uma unidade existente: cadastra uma antes
            var nova = new UnidadeInputViewModel
            {
                Nome = "Unidade Teste",
                Estado = "SP",
                Cidade = "São Paulo",
                Segmento = "Comercial"
            };
            var criacao = await _client.PostAsJsonAsync("/api/unidades", nova);
            criacao.EnsureSuccessStatusCode();
            var unidade = await criacao.Content.ReadFromJsonAsync<UnidadeViewModel>();

            var response = await _client.GetAsync($"/api/unidades/{unidade!.Id}/indicadores");
            response.EnsureSuccessStatusCode();
        }
    }
}
