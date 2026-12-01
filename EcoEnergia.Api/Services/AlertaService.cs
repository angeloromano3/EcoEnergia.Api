using EcoEnergia.Api.Data;
using EcoEnergia.Api.Models;
using EcoEnergia.Api.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcoEnergia.Api.Services
{
    // Contrato do service (o controller conhece só a interface)
    public interface IAlertaService
    {
        Task<PaginaViewModel<AlertaViewModel>> ListarAsync(
            int pagina, int tamanho, long? unidadeId = null, bool? pendentes = null);
        Task<AlertaViewModel?> BuscarPorIdAsync(long id);
        Task<AlertaViewModel?> ResolverAsync(long id);

        // Chamado pelo POST de consumo: soma na meta e cria o alerta se estourar
        Task VerificarMetaAsync(long dispositivoId, DateTime dataMedicao, decimal kwh);
    }

    public class AlertaService : IAlertaService
    {
        private readonly AppDbContext _context;

        public AlertaService(AppDbContext context)
        {
            _context = context;
        }

        // Listagem paginada com filtros opcionais (unidade e pendentes)
        public async Task<PaginaViewModel<AlertaViewModel>> ListarAsync(
            int pagina, int tamanho, long? unidadeId = null, bool? pendentes = null)
        {
            var consulta = _context.Alertas.AsNoTracking();

            if (unidadeId.HasValue)
                consulta = consulta.Where(a => a.UnidadeId == unidadeId.Value);

            if (pendentes == true)
                consulta = consulta.Where(a => a.Resolucao == "P");

            var total = await consulta.CountAsync();

            // Mais recentes primeiro
            var itens = await consulta
                .OrderByDescending(a => a.DataAlerta)
                .ThenByDescending(a => a.Id)
                .Skip((pagina - 1) * tamanho)
                .Take(tamanho)
                .Select(a => new AlertaViewModel
                {
                    Id = a.Id,
                    UnidadeId = a.UnidadeId,
                    DispositivoId = a.DispositivoId,
                    DataAlerta = a.DataAlerta,
                    Severidade = a.Severidade,
                    Motivo = a.Motivo,
                    Resolucao = a.Resolucao
                })
                .ToListAsync();

            return new PaginaViewModel<AlertaViewModel>
            {
                Itens = itens,
                Pagina = pagina,
                Tamanho = tamanho,
                TotalItens = total
            };
        }

        public async Task<AlertaViewModel?> BuscarPorIdAsync(long id)
        {
            var alerta = await _context.Alertas.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
            return alerta == null ? null : ParaViewModel(alerta);
        }

        // Marca o alerta como resolvido ("R")
        public async Task<AlertaViewModel?> ResolverAsync(long id)
        {
            var alerta = await _context.Alertas.FindAsync(id);
            if (alerta == null) return null;

            alerta.Resolucao = "R";
            await _context.SaveChangesAsync();

            return ParaViewModel(alerta);
        }

        // Alerta automático: soma o consumo na meta do mês e, se passar do limite,
        // marca a meta como ESTOURADA e cria um alerta pendente (se ainda não houver um)
        public async Task VerificarMetaAsync(long dispositivoId, DateTime dataMedicao, decimal kwh)
        {
            // 1. Acha a unidade do dispositivo
            var dispositivo = await _context.Dispositivos
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == dispositivoId);
            if (dispositivo == null) return;

            // 2. Acha a meta da unidade no mês e ano da medição
            var meta = await _context.Metas.FirstOrDefaultAsync(m =>
                m.UnidadeId == dispositivo.UnidadeId &&
                m.Mes == dataMedicao.Month &&
                m.Ano == dataMedicao.Year);
            if (meta == null) return; // sem meta no mês, não tem o que verificar

            // 3. Soma o consumo no acumulado da meta
            meta.KwhAcumulado += kwh;

            // 4. Passou do limite: marca a meta e cria o alerta
            if (meta.KwhAcumulado > meta.MetaMaxKwh)
            {
                meta.Status = "ESTOURADA";

                // Só cria alerta novo se a unidade não tiver nenhum pendente
                // (CountAsync(...) > 0 porque o Oracle da FIAP não aceita o SQL do AnyAsync)
                var jaTemPendente = await _context.Alertas.CountAsync(a =>
                    a.UnidadeId == meta.UnidadeId && a.Resolucao == "P") > 0;

                if (!jaTemPendente)
                {
                    _context.Alertas.Add(new AlertaIncidente
                    {
                        UnidadeId = meta.UnidadeId,
                        DispositivoId = dispositivoId,
                        // Data da medição, para o alerta cair no mesmo mês da meta
                        DataAlerta = dataMedicao,
                        Severidade = "ALTA",
                        Motivo = $"Consumo de {meta.KwhAcumulado:0.##} kWh ultrapassou a meta de {meta.MetaMaxKwh:0.##} kWh em {meta.Mes:00}/{meta.Ano}.",
                        Resolucao = "P"
                    });
                }
            }

            // Salva a meta e o alerta juntos
            await _context.SaveChangesAsync();
        }

        // Converte o Model (tabela) no ViewModel (o que a API devolve)
        private static AlertaViewModel ParaViewModel(AlertaIncidente a) => new()
        {
            Id = a.Id,
            UnidadeId = a.UnidadeId,
            DispositivoId = a.DispositivoId,
            DataAlerta = a.DataAlerta,
            Severidade = a.Severidade,
            Motivo = a.Motivo,
            Resolucao = a.Resolucao
        };
    }
}