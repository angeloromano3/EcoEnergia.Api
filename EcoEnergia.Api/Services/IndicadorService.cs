using EcoEnergia.Api.Data;
using EcoEnergia.Api.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcoEnergia.Api.Services
{
    // Contrato do service (o controller conhece só a interface)
    public interface IIndicadorService
    {
        Task<IndicadorViewModel?> CalcularAsync(long unidadeId, int mes, int ano);
    }

    public class IndicadorService : IIndicadorService
    {
        private readonly AppDbContext _context;

        public IndicadorService(AppDbContext context)
        {
            _context = context;
        }

        // Devolve null se a unidade não existir
        public async Task<IndicadorViewModel?> CalcularAsync(long unidadeId, int mes, int ano)
        {
            var unidadeExiste = await _context.Unidades.CountAsync(u => u.Id == unidadeId) > 0;
            if (!unidadeExiste) return null;

            // Intervalo do mês consultado: do dia 1 até antes do dia 1 do mês seguinte
            var inicio = new DateTime(ano, mes, 1);
            var fim = inicio.AddMonths(1);

            // Consumos dos dispositivos da unidade dentro do mês
            var consumosDoMes = _context.Consumos
                .AsNoTracking()
                .Where(c => c.Dispositivo!.UnidadeId == unidadeId
                         && c.DataMedicao >= inicio
                         && c.DataMedicao < fim);

            var consumoTotal = await consumosDoMes.SumAsync(c => (decimal?)c.KwhConsumido) ?? 0m;
            var custoTotal = await consumosDoMes.SumAsync(c => (decimal?)c.CustoEstimado) ?? 0m;

            // Meta da unidade no mês (pode não existir)
            var meta = await _context.Metas
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.UnidadeId == unidadeId && m.Mes == mes && m.Ano == ano);

            // Protege contra divisão por zero
            var percentual = meta != null && meta.MetaMaxKwh > 0
                ? decimal.Round(consumoTotal / meta.MetaMaxKwh * 100, 2)
                : 0m;

            // Alertas pendentes da unidade dentro do mês
            var alertasPendentes = await _context.Alertas.CountAsync(a =>
                a.UnidadeId == unidadeId
                && a.Resolucao == "P"
                && a.DataAlerta >= inicio
                && a.DataAlerta < fim);

            return new IndicadorViewModel
            {
                UnidadeId = unidadeId,
                Mes = mes,
                Ano = ano,
                ConsumoTotalKwh = consumoTotal,
                MetaMaxKwh = meta?.MetaMaxKwh,
                PercentualMetaUsada = percentual,
                CustoEstimadoTotal = custoTotal,
                AlertasPendentes = alertasPendentes
            };
        }
    }
}