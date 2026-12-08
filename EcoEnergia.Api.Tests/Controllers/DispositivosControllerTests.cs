namespace EcoEnergia.Api.Tests.Controllers
{
    public class DispositivosControllerTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public DispositivosControllerTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Get_ListarDispositivos_DeveRetornar200()
        {
            var response = await _client.GetAsync("/api/dispositivos?pagina=1&tamanho=10");
            response.EnsureSuccessStatusCode();
        }
    }
}
