using Microsoft.EntityFrameworkCore;
using NixCore.Data;
using NixCore.Interfaces;
using NixCore.Models;

namespace NixCore.Services
{
    public class LancamentoService : ILancamento
    {
        private readonly NixCoreContext _context;

        public LancamentoService(NixCoreContext context)
        {
            _context = context;
        }

        // Consultar todos os lançamentos
        public async Task<List<Lancamento>> ObterTodosAsync()
        {
            return await _context.Lancamentos
                .Include(l => l.Categoria)
                .AsNoTracking()
                .ToListAsync();
        }

        // Consultar lançamento por ID
        public async Task<Lancamento?> ObterPorIdAsync(int id)
        {
            return await _context.Lancamentos
                .Include(l => l.Categoria)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        // Cadastrar lançamento
        public async Task CriarAsync(Lancamento lancamento)
        {
            if (lancamento.Valor <= 0)
            {
                throw new InvalidOperationException("O valor deve ser maior que zero.");
            }

            bool categoriaExiste = await _context.Categorias
                .AnyAsync(c => c.Id == lancamento.CategoriaId);

            if (!categoriaExiste)
            {
                throw new InvalidOperationException("A categoria informada não existe.");
            }

            _context.Lancamentos.Add(lancamento);

            await _context.SaveChangesAsync();
        }

        // Atualizar lançamento
        public async Task AtualizarAsync(Lancamento lancamento)
        {
            var existente = await _context.Lancamentos
                .FindAsync(lancamento.Id);

            if (existente == null)
            {
                throw new KeyNotFoundException("Lançamento não encontrado.");
            }

            if (lancamento.Valor <= 0)
            {
                throw new InvalidOperationException("O valor deve ser maior que zero.");
            }

            bool categoriaExiste = await _context.Categorias
                .AnyAsync(c => c.Id == lancamento.CategoriaId);

            if (!categoriaExiste)
            {
                throw new InvalidOperationException("A categoria informada não existe.");
            }

            existente.Descricao = lancamento.Descricao;
            existente.Valor = lancamento.Valor;
            existente.Tipo = lancamento.Tipo;
            existente.Data = lancamento.Data;
            existente.CategoriaId = lancamento.CategoriaId;

            await _context.SaveChangesAsync();
        }

        // Excluir lançamento
        public async Task ExcluirAsync(int id)
        {
            var lancamento = await _context.Lancamentos
                .FindAsync(id);

            if (lancamento == null)
            {
                throw new KeyNotFoundException("Lançamento não encontrado.");
            }

            _context.Lancamentos.Remove(lancamento);

            await _context.SaveChangesAsync();
        }
    }
}