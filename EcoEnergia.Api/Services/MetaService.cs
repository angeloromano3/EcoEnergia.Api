using EcoEnergia.Api.Data;
using EcoEnergia.Api.Models;
using EcoEnergia.Api.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcoEnergia.Api.Services
{
    // Contrato do service (o controller conhece só a interface)
    public interface IMetaService
    {
        Task<PaginaViewModel<MetaViewModel>> ListarAsync(int pagina, int tamanho);
        Task<MetaViewModel?> BuscarPorIdAsync(long id);
        Task<MetaViewModel> CriarAsync(MetaInputViewModel input);
        Task<MetaViewModel?> AtualizarAsync(long id, MetaInputViewModel input);
    }

    public class MetaService : IMetaService
    {
        private readonly AppDbContext _context;

        public MetaService(AppDbContext context)
        {
            _context = context;
        }

        // Listagem paginada: busca só a página pedida no banco
        public async Task<PaginaViewModel<MetaViewModel>> ListarAsync(int pagina, int tamanho)
        {
            if (pagina < 1) pagina = 1;
            if (tamanho < 1) tamanho = 10;

            var consulta = _context.Metas.AsNoTracking();

            var total = await consulta.CountAsync();

            var itens = await consulta
                .OrderBy(m => m.Id)
                .Skip((pagina - 1) * tamanho)
                .Take(tamanho)
                .Select(m => ParaViewModel(m))
                .ToListAsync();

            return new PaginaViewModel<MetaViewModel>
            {
                Itens = itens,
                Pagina = pagina,
                Tamanho = tamanho,
                TotalItens = total
            };
        }

        public async Task<MetaViewModel?> BuscarPorIdAsync(long id)
        {
            var meta = await _context.Metas.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            return meta == null ? null : ParaViewModel(meta);
        }

        public async Task<MetaViewModel> CriarAsync(MetaInputViewModel input)
        {
            await ValidarAsync(input, 0);

            var meta = new MetaEnergia
            {
                UnidadeId = input.UnidadeId,
                Mes = input.Mes,
                Ano = input.Ano,
                MetaMaxKwh = input.MetaMaxKwh,
                KwhAcumulado = 0,
                Status = "EM_ANDAMENTO"
            };

            _context.Metas.Add(meta);
            await _context.SaveChangesAsync();

            return ParaViewModel(meta);
        }

        public async Task<MetaViewModel?> AtualizarAsync(long id, MetaInputViewModel input)
        {
            var meta = await _context.Metas.FindAsync(id);
            if (meta == null) return null;

            await ValidarAsync(input, id);

            meta.UnidadeId = input.UnidadeId;
            meta.Mes = input.Mes;
            meta.Ano = input.Ano;
            meta.MetaMaxKwh = input.MetaMaxKwh;

            await _context.SaveChangesAsync();
            return ParaViewModel(meta);
        }

        // Regras de negócio: a unidade existe e só pode ter UMA meta por mês/ano
        // (idIgnorar = id da própria meta no PUT, para ela não conflitar consigo mesma)
        // Obs.: usa CountAsync(...) > 0 porque o Oracle da FIAP não aceita o SQL do AnyAsync
        private async Task ValidarAsync(MetaInputViewModel input, long idIgnorar)
        {
            var unidadeExiste = await _context.Unidades
                .CountAsync(u => u.Id == input.UnidadeId) > 0;
            if (!unidadeExiste)
                throw new InvalidOperationException("Unidade não encontrada.");

            var duplicada = await _context.Metas.CountAsync(m =>
                m.UnidadeId == input.UnidadeId &&
                m.Mes == input.Mes &&
                m.Ano == input.Ano &&
                m.Id != idIgnorar) > 0;

            if (duplicada)
                throw new InvalidOperationException(
                    $"Já existe uma meta para a unidade {input.UnidadeId} em {input.Mes:00}/{input.Ano}.");
        }

        // Converte o Model (tabela) no ViewModel (o que a API devolve)
        private static MetaViewModel ParaViewModel(MetaEnergia m) => new()
        {
            Id = m.Id,
            UnidadeId = m.UnidadeId,
            Mes = m.Mes,
            Ano = m.Ano,
            MetaMaxKwh = m.MetaMaxKwh,
            KwhAcumulado = m.KwhAcumulado,
            Status = m.Status
        };
    }
}