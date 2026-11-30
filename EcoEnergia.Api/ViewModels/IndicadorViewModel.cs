namespace EcoEnergia.Api.ViewModels
{
    // Saída do endpoint de indicadores da unidade
    public class IndicadorViewModel
    {
        public long UnidadeId { get; set; }
        public int Mes { get; set; }
        public int Ano { get; set; }

        // Soma dos kWh de todos os dispositivos da unidade no mês
        public decimal ConsumoTotalKwh { get; set; }

        // Limite da meta do mês (null se a unidade não tem meta nesse mês)
        public decimal? MetaMaxKwh { get; set; }

        // Quanto da meta já foi usado, em % (0 se não há meta)
        public decimal PercentualMetaUsada { get; set; }

        // Soma do custo estimado dos consumos do mês
        public decimal CustoEstimadoTotal { get; set; }

        // Alertas ainda pendentes (Resolucao = "P") no mês
        public int AlertasPendentes { get; set; }
    }
}