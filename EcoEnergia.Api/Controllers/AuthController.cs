using EcoEnergia.Api.Services;
using EcoEnergia.Api.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EcoEnergia.Api.Controllers
{
    // Rota base: /api/auth (só login; cadastro de usuário não faz parte do escopo)
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        // POST /api/auth/login  { "usuario": "admin", "senha": "..." }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginInputViewModel input)
        {
            var token = await _service.LoginAsync(input);

            if (token == null)
            {
                return Problem(
                    statusCode: 401,
                    title: "Usuário ou senha inválidos.");
            }

            return Ok(token);
        }
    }
}
