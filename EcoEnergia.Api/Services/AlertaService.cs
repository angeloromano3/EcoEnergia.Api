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