namespace EcoEnergia.Api.Tests.Controllers
{
    public class UnidadesControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public UnidadesControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Get_ListarUnidades_DeveRetornar200()
        {
            var response = await _client.GetAsync("/api/unidades?pagina=1&tamanho=10");
            response.EnsureSuccessStatusCode();
        }
    }
}
