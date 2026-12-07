using EcoEnergia.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoEnergia.Api.Controllers
{
    // Rota base: /api/alertas (não tem POST: o alerta nasce sozinho ao registrar consumo)
    [ApiController]
    [Route("api/[controller]")]
    public class AlertasController : ControllerBase
    {
        private readonly IAlertaService _service;

        public AlertasController(IAlertaService service)
        {
            _service = service;
        }

        // GET /api/alertas?pagina=1&tamanho=10&unidadeId=1&pendentes=true
        [HttpGet]
        public async Task<IActionResult> Listar(
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanho = 10,
            [FromQuery] long? unidadeId = null,
            [FromQuery] bool? pendentes = null)
        {
            // Proteção: página mínima 1 e no máximo 50 itens por página
            if (pagina < 1) pagina = 1;
            if (tamanho < 1 || tamanho > 50) tamanho = 10;

            var resultado = await _service.ListarAsync(pagina, tamanho, unidadeId, pendentes);
            return Ok(resultado);
        }

        // GET /api/alertas/5
        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarPorId(long id)
        {
            var alerta = await _service.BuscarPorIdAsync(id);
            return alerta == null
                ? Problem(statusCode: 404, title: "Alerta não encontrado.")
                : Ok(alerta);
        }

        // PUT /api/alertas/5/resolver
        [Authorize]
        [HttpPut("{id}/resolver")]
        public async Task<IActionResult> Resolver(long id)
        {
            var resolvido = await _service.ResolverAsync(id);
            return resolvido == null
                ? Problem(statusCode: 404, title: "Alerta não encontrado.")
                : Ok(resolvido);
        }
    }
}