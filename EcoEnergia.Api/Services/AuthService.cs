using System.Security.Claims;
using System.Text;
using EcoEnergia.Api.Data;
using EcoEnergia.Api.Options;
using EcoEnergia.Api.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace EcoEnergia.Api.Services
{
    // Contrato do login (só login: não há cadastro/edição de usuário).
    public interface IAuthService
    {
        // Devolve o token JWT, ou null se usuário/senha estiverem errados.
        Task<TokenViewModel?> LoginAsync(LoginInputViewModel input);
    }

    public class AuthService : IAuthService
    {
        // Hash falso, usado só pra gastar o mesmo tempo quando o usuário não existe
        // (evita descobrir quais usuários existem medindo o tempo da resposta).
        private static readonly string HashFalso = BCrypt.Net.BCrypt.HashPassword("senha-falsa-para-igualar-tempo", 11);

        private readonly AppDbContext _context;
        private readonly JwtOptions _jwt;

        public AuthService(AppDbContext context, IOptions<JwtOptions> jwt)
        {
            _context = context;
            _jwt = jwt.Value;
        }

        public async Task<TokenViewModel?> LoginAsync(LoginInputViewModel input)
        {
            // NomeUsuario é a chave da tabela TB_ECO_USUARIO
            var usuario = await _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.NomeUsuario == input.Usuario);

            var hash = usuario?.SenhaHash ?? HashFalso;
            var senhaConfere = SenhaConfere(input.Senha, hash);

            // Mesma resposta (null) pra "usuário não existe", "inativo" e "senha errada"
            if (usuario == null || usuario.Ativo != "S" || !senhaConfere)
                return null;

            return new TokenViewModel { Token = GerarToken(usuario.NomeUsuario) };
        }

        // BCrypt.Verify lança exceção se o hash gravado no banco estiver malformado
        private static bool SenhaConfere(string senha, string hash)
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(senha, hash);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private string GerarToken(string nomeUsuario)
        {
            var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));

            var descritor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, nomeUsuario),
                    new Claim(JwtRegisteredClaimNames.Name, nomeUsuario),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                }),
                Issuer = _jwt.Issuer,
                Audience = _jwt.Audience,
                Expires = DateTime.UtcNow.AddMinutes(_jwt.ExpiracaoMinutos),
                SigningCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256)
            };

            return new JsonWebTokenHandler().CreateToken(descritor);
        }
    }
}
