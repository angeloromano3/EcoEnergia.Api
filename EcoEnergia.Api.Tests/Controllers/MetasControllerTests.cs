namespace EcoEnergia.Api.Tests.Controllers
{
    public class MetasControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public MetasControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Get_ListarMetas_DeveRetornar200()
        {
            var response = await _client.GetAsync("/api/metas?pagina=1&tamanho=10");
            response.EnsureSuccessStatusCode();
        }
    }
}
