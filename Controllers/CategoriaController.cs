using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NixCore.Data;
using NixCore.Models;
using NixCore.Services;
using NixCore.Interfaces;

namespace NixCore.Controllers
{
    public class CategoriaController : Controller
    {
        private readonly ICategoria _categoriaService;

        public CategoriaController(ICategoria categoriaService)
        {
            _categoriaService = categoriaService;
        }

        // Listar categorias
        public async Task<IActionResult> Index()
        {
            var categorias = await _categoriaService.ObterTodasAsync();

            return View(categorias);
        }

        // Abrir formulário de cadastro
        [HttpGet]
        public IActionResult Criar()
        {
            return View();
        }

        // Salvar categoria
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(Categoria categoria)
        {
            if (!ModelState.IsValid)
                return View(categoria);

            try
            {
                await _categoriaService.CriarAsync(categoria);

                TempData["Sucesso"] = "Categoria cadastrada com sucesso!";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                return View(categoria);
            }
        }

        // Abrir formulário de edição
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var categoria = await _categoriaService.ObterPorIdAsync(id);

            if (categoria == null)
                return NotFound();

            return View(categoria);
        }

        // Salvar edição
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Categoria categoria)
        {
            if (id != categoria.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(categoria);

            try
            {
                await _categoriaService.AtualizarAsync(categoria);

                TempData["Sucesso"] = "Categoria atualizada com sucesso!";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                return View(categoria);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // Excluir categoria
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            try
            {
                await _categoriaService.ExcluirAsync(id);

                TempData["Sucesso"] = "Categoria excluída com sucesso!";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Erro"] = ex.Message;
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}