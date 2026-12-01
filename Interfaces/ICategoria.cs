using NixCore.Models;

namespace NixCore.Interfaces
{
    public interface ICategoria
    {
        Task<List<Categoria>> ObterTodasAsync();

        Task<Categoria?> ObterPorIdAsync(int id);

        Task CriarAsync(Categoria categoria);

        Task AtualizarAsync(Categoria categoria);

        Task ExcluirAsync(int id);
    }
}