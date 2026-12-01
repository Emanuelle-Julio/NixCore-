using Microsoft.EntityFrameworkCore;
using NixCore.Data;
using NixCore.Interfaces;
using NixCore.Models;

namespace NixCore.Services
{
    public class CategoriaService : ICategoria
    {
        private readonly NixCoreContext _context;

        public CategoriaService(NixCoreContext context)
        {
            _context = context;
        }

        // Consultar todas as categorias
        public async Task<List<Categoria>> ObterTodasAsync()
        {
            return await _context.Categorias
                .AsNoTracking()
                .ToListAsync();
        }

        // Consultar categoria por ID
        public async Task<Categoria?> ObterPorIdAsync(int id)
        {
            return await _context.Categorias
                .FindAsync(id);
        }

        // Cadastrar categoria
        public async Task CriarAsync(Categoria categoria)
        {
            categoria.Nome = categoria.Nome.Trim();

            bool existe = await _context.Categorias.AnyAsync(c =>
                c.Nome.ToLower() == categoria.Nome.ToLower()
                && c.Tipo == categoria.Tipo);

            if (existe)
            {
                throw new InvalidOperationException("Já existe uma categoria com esse nome e tipo.");
            }

            _context.Categorias.Add(categoria);

            await _context.SaveChangesAsync();
        }

        // Atualizar categoria
        public async Task AtualizarAsync(Categoria categoria)
        {
            var categoriaExistente = await _context.Categorias
                .FindAsync(categoria.Id);

            if (categoriaExistente == null)
            {
                throw new KeyNotFoundException("Categoria não encontrada.");
            }

            string nome = categoria.Nome.Trim();

            bool existe = await _context.Categorias.AnyAsync(c =>
                c.Id != categoria.Id
                && c.Nome.ToLower() == nome.ToLower()
                && c.Tipo == categoria.Tipo);

            if (existe)
            {
                throw new InvalidOperationException("Já existe outra categoria com esse nome e tipo.");
            }

            categoriaExistente.Nome = nome;
            categoriaExistente.Tipo = categoria.Tipo;

            await _context.SaveChangesAsync();
        }

        // Excluir categoria
        public async Task ExcluirAsync(int id)
        {
            var categoria = await _context.Categorias
                .FindAsync(id);

            if (categoria == null)
            {
                throw new KeyNotFoundException("Categoria não encontrada.");
            }

            bool possuiLancamentos = await _context.Lancamentos
                .AnyAsync(l => l.CategoriaId == id);

            if (possuiLancamentos)
            {
                throw new InvalidOperationException("Não é possível excluir uma categoria que possui lançamentos.");
            }

            _context.Categorias.Remove(categoria);

            await _context.SaveChangesAsync();
        }
    }
}