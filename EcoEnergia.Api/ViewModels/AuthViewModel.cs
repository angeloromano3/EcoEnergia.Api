using System.ComponentModel.DataAnnotations;

namespace EcoEnergia.Api.ViewModels
{
    // Dados que o cliente MANDA no login: { "usuario": "...", "senha": "..." }
    public class LoginInputViewModel
    {
        [Required(ErrorMessage = "O usuário é obrigatório.")]
        [StringLength(80, ErrorMessage = "O usuário pode ter no máximo 80 caracteres.")]
        public string Usuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [StringLength(72, ErrorMessage = "A senha pode ter no máximo 72 caracteres.")]
        public string Senha { get; set; } = string.Empty;
    }

    // Dado que a API DEVOLVE no login: { "token": "..." }
    public class TokenViewModel
    {
        public string Token { get; set; } = string.Empty;
    }
}
