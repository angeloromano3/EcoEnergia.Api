namespace EcoEnergia.Api.Tests.Controllers
{
    public class ConsumosControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public ConsumosControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Get_ListarConsumos_DeveRetornar200()
        {
            var response = await _client.GetAsync("/api/consumos?pagina=1&tamanho=10");
            response.EnsureSuccessStatusCode();
        }
    }
}
