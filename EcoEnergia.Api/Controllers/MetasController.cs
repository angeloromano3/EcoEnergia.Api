using EcoEnergia.Api.Services;
using EcoEnergia.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoEnergia.Api.Controllers
{
    // Rota base: /api/metas
    [ApiController]
    [Route("api/[controller]")]
    public class MetasController : ControllerBase
    {
        private readonly IMetaService _service;

        // O service chega aqui sozinho (registrado no Program.cs)
        public MetasController(IMetaService service)
        {
            _service = service;
        }

        // GET /api/metas?pagina=1&tamanho=10
        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery] int pagina = 1, [FromQuery] int tamanho = 10)
        {
            // Proteção: página mínima 1 e no máximo 50 itens por página
            if (pagina < 1) pagina = 1;
            if (tamanho < 1 || tamanho > 50) tamanho = 10;

            var resultado = await _service.ListarAsync(pagina, tamanho);
            return Ok(resultado);
        }

        // GET /api/metas/5
        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarPorId(long id)
        {
            var meta = await _service.BuscarPorIdAsync(id);
            return meta == null
                ? Problem(statusCode: 404, title: "Meta não encontrada.")
                : Ok(meta);
        }

        // POST /api/metas
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] MetaInputViewModel input)
        {
            try
            {
                var criada = await _service.CriarAsync(input);
                // Devolve 201 Created com o endereço da nova meta
                return CreatedAtAction(nameof(BuscarPorId), new { id = criada.Id }, criada);
            }
            catch (InvalidOperationException ex)
            {
                // Meta duplicada (mesma unidade, mês e ano) ou unidade inexistente
                return Problem(statusCode: 400, title: ex.Message);
            }
        }

        // PUT /api/metas/5
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(long id, [FromBody] MetaInputViewModel input)
        {
            try
            {
                var atualizada = await _service.AtualizarAsync(id, input);
                return atualizada == null
                    ? Problem(statusCode: 404, title: "Meta não encontrada.")
                    : Ok(atualizada);
            }
            catch (InvalidOperationException ex)
            {
                return Problem(statusCode: 400, title: ex.Message);
            }
        }
    }
}