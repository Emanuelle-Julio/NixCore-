
using Microsoft.AspNetCore.Mvc;
using NixCore.Models;
using NixCore.Interfaces;

namespace NixCore.Controllers
{
    public class LancamentoController : Controller
    {
        private readonly ILancamento _lancamentoService;
        private readonly ICategoria _categoriaService;

        public LancamentoController(
            ILancamento lancamentoService,
            ICategoria categoriaService)
        {
            _lancamentoService = lancamentoService;
            _categoriaService = categoriaService;
        }

        // Carregar categorias para os formulários
        private async Task CarregarCategoriasAsync()
        {
            ViewBag.Categorias =
                await _categoriaService.ObterTodasAsync();
        }

        // Listar lançamentos
        public async Task<IActionResult> Index()
        {
            var lancamentos =
                await _lancamentoService.ObterTodosAsync();

            return View(lancamentos);
        }

        // Abrir cadastro
        [HttpGet]
        public async Task<IActionResult> Criar()
        {
            await CarregarCategoriasAsync();

            return View();
        }

        // Cadastrar lançamento
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(Lancamento lancamento)
        {
            if (!ModelState.IsValid)
            {
                await CarregarCategoriasAsync();
                return View(lancamento);
            }

            try
            {
                await _lancamentoService.CriarAsync(lancamento);

                TempData["Sucesso"] =
                    "Lançamento cadastrado com sucesso!";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await CarregarCategoriasAsync();

                return View(lancamento);
            }
        }

        // Abrir edição
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var lancamento =
                await _lancamentoService.ObterPorIdAsync(id);

            if (lancamento == null)
                return NotFound();

            await CarregarCategoriasAsync();

            return View(lancamento);
        }

        // Atualizar lançamento
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            int id,
            Lancamento lancamento)
        {
            if (id != lancamento.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                await CarregarCategoriasAsync();
                return View(lancamento);
            }

            try
            {
                await _lancamentoService.AtualizarAsync(lancamento);

                TempData["Sucesso"] =
                    "Lançamento atualizado com sucesso!";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await CarregarCategoriasAsync();

                return View(lancamento);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // Excluir lançamento
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            try
            {
                await _lancamentoService.ExcluirAsync(id);

                TempData["Sucesso"] =
                    "Lançamento excluído com sucesso!";
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
