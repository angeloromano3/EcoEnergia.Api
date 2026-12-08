namespace EcoEnergia.Api.Tests.Controllers
{
    public class AlertasControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public AlertasControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Get_ListarAlertas_DeveRetornar200()
        {
            var response = await _client.GetAsync("/api/alertas?pagina=1&tamanho=10");
            response.EnsureSuccessStatusCode();
        }
    }
}
