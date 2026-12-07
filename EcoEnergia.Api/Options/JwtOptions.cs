using System.ComponentModel.DataAnnotations;

namespace EcoEnergia.Api.Options
{
    // Espelha a seção "Jwt" dos User Secrets:
    // "Jwt": { "Key": "...", "Issuer": "EcoEnergia.Api", "Audience": "EcoEnergia.Api" }
    public class JwtOptions
    {
        public const string Secao = "Jwt";

        // Chave usada para assinar o token (HS256 exige pelo menos 32 caracteres)
        [Required(ErrorMessage = "Jwt:Key não configurada nos User Secrets.")]
        [MinLength(32, ErrorMessage = "Jwt:Key precisa ter pelo menos 32 caracteres.")]
        public string Key { get; set; } = string.Empty;

        [Required(ErrorMessage = "Jwt:Issuer não configurado nos User Secrets.")]
        public string Issuer { get; set; } = string.Empty;

        [Required(ErrorMessage = "Jwt:Audience não configurada nos User Secrets.")]
        public string Audience { get; set; } = string.Empty;

        // Tempo de vida do token, em minutos (não precisa estar nos secrets)
        public int ExpiracaoMinutos { get; set; } = 120;
    }
}
