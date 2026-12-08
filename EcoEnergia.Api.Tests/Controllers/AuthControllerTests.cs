using System.Net;
using System.Net.Http.Json;
using EcoEnergia.Api.ViewModels;

namespace EcoEnergia.Api.Tests.Controllers
{
    public class AuthControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public AuthControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Post_LoginComUsuarioDeTeste_DeveRetornar200ComToken()
        {
            var login = new LoginInputViewModel { Usuario = "admin", Senha = "Admin@123" };

            var response = await _client.PostAsJsonAsync("/api/auth/login", login);
            response.EnsureSuccessStatusCode();

            var token = await response.Content.ReadFromJsonAsync<TokenViewModel>();
            Assert.False(string.IsNullOrWhiteSpace(token?.Token));
        }

        [Fact]
        public async Task Post_UnidadeSemToken_DeveRetornar401()
        {
            var nova = new UnidadeInputViewModel { Nome = "Sem Token", Estado = "SP", Cidade = "São Paulo", Segmento = "Comercial" };

            var response = await _client.PostAsJsonAsync("/api/unidades", nova);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
