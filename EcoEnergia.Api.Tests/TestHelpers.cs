using System.Net.Http.Headers;
using System.Net.Http.Json;
using EcoEnergia.Api.ViewModels;

namespace EcoEnergia.Api.Tests
{
    internal static class TestHelpers
    {
        // Faz login com o usuário de teste (admin / Admin@123) e coloca o Bearer Token no client
        public static async Task AutenticarAsync(HttpClient client)
        {
            var login = new LoginInputViewModel { Usuario = "admin", Senha = "Admin@123" };
            var response = await client.PostAsJsonAsync("/api/auth/login", login);
            response.EnsureSuccessStatusCode();

            var token = await response.Content.ReadFromJsonAsync<TokenViewModel>();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token!.Token);
        }
    }
}
