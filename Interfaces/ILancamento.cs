using NixCore.Models;

namespace NixCore.Interfaces
{
    public interface ILancamento
    {
        Task<List<Lancamento>> ObterTodosAsync();

        Task<Lancamento?> ObterPorIdAsync(int id);

        Task CriarAsync(Lancamento lancamento);

        Task AtualizarAsync(Lancamento lancamento);

        Task ExcluirAsync(int id);
    }
}