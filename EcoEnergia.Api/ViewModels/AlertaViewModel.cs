namespace EcoEnergia.Api.ViewModels
{
    // Saída: o que a API devolve (alertas não têm entrada, porque nascem sozinhos)
    public class AlertaViewModel
    {
        public long Id { get; set; }
        public long UnidadeId { get; set; }
        public long? DispositivoId { get; set; }
        public DateTime DataAlerta { get; set; }
        public string Severidade { get; set; } = string.Empty;
        public string Motivo { get; set; } = string.Empty;

        // "P" = pendente, "R" = resolvido
        public string Resolucao { get; set; } = string.Empty;
    }
}