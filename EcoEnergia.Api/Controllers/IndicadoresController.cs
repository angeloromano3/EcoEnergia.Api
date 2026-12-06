using EcoEnergia.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcoEnergia.Api.Controllers
{
    // Rota: /api/unidades/{id}/indicadores
    [ApiController]
    [Route("api/unidades/{id}/indicadores")]
    public class IndicadoresController : ControllerBase
    {
        private readonly IIndicadorService _service;

        public IndicadoresController(IIndicadorService service)
        {
            _service = service;
        }

        // GET /api/unidades/1/indicadores?mes=11&ano=2026
        // Se mes e ano não vierem, usa o mês e o ano atuais
        [HttpGet]
        public async Task<IActionResult> Obter(long id, [FromQuery] int? mes, [FromQuery] int? ano)
        {
            var mesConsulta = mes ?? DateTime.Now.Month;
            var anoConsulta = ano ?? DateTime.Now.Year;

            if (mesConsulta < 1 || mesConsulta > 12)
                return Problem(statusCode: 400, title: "O mês deve estar entre 1 e 12.");

            if (anoConsulta < 2020 || anoConsulta > 2100)
                return Problem(statusCode: 400, title: "O ano deve estar entre 2020 e 2100.");

            var indicadores = await _service.CalcularAsync(id, mesConsulta, anoConsulta);
            return indicadores == null
                ? Problem(statusCode: 404, title: "Unidade não encontrada.")
                : Ok(indicadores);
        }
    }
}