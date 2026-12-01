using System.ComponentModel.DataAnnotations;

namespace EcoEnergia.Api.ViewModels
{
    // Entrada (POST e PUT): só os campos que o usuário pode enviar
    public class MetaInputViewModel
    {
        [Range(1, long.MaxValue, ErrorMessage = "Informe a unidade da meta.")]
        public long UnidadeId { get; set; }

        [Range(1, 12, ErrorMessage = "O mês deve estar entre 1 e 12.")]
        public int Mes { get; set; }

        [Range(2020, 2100, ErrorMessage = "O ano deve estar entre 2020 e 2100.")]
        public int Ano { get; set; }

        [Range(typeof(decimal), "0.01", "999999999",
            ParseLimitsInInvariantCulture = true,
            ConvertValueInInvariantCulture = true,
            ErrorMessage = "A meta máxima deve ser maior que zero.")]
          public decimal MetaMaxKwh { get; set; }
    }

    // Saída: o que a API devolve
    public class MetaViewModel
    {
        public long Id { get; set; }
        public long UnidadeId { get; set; }
        public int Mes { get; set; }
        public int Ano { get; set; }
        public decimal MetaMaxKwh { get; set; }
        public decimal KwhAcumulado { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}