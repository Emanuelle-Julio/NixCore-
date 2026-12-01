using Microsoft.AspNetCore.Mvc;
using NixCore.Interfaces;
using NixCore.Models;
using NixCore.ViewModels;
using System.Diagnostics;
using System.Globalization;

namespace NixCore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILancamento _lancamentoService;

        public HomeController(ILancamento lancamentoService)
        {
            _lancamentoService = lancamentoService;
        }

        public async Task<IActionResult> Index()
        {
            var lancamentos =
                await _lancamentoService.ObterTodosAsync();

            var hoje = DateTime.Today;

            // Primeiro dia do mês atual
            var inicioMesAtual = new DateTime(
                hoje.Year, hoje.Month, 1);

            // Primeiro dia do próximo mês
            var inicioProximoMes = inicioMesAtual.AddMonths(1);

            // Lançamentos do mês atual
            var lancamentosMesAtual = lancamentos
                .Where(l => l.Data >= inicioMesAtual &&
                            l.Data < inicioProximoMes)
                .ToList();

            var resumo = new ResumoFinanceiroViewModel
            {
                TotalReceitas = lancamentosMesAtual
                    .Where(l => l.Tipo == "Entrada")
                    .Sum(l => l.Valor),

                TotalDespesas = lancamentosMesAtual
                    .Where(l => l.Tipo == "Saída")
                    .Sum(l => l.Valor)
            };

            resumo.Saldo =
                resumo.TotalReceitas - resumo.TotalDespesas;

            // Preparar os últimos 12 meses
            var inicioPeriodo = inicioMesAtual.AddMonths(-11);

            var cultura = new CultureInfo("pt-BR");

            for (int i = 0; i < 12; i++)
            {
                var inicioMes = inicioPeriodo.AddMonths(i);
                var fimMes = inicioMes.AddMonths(1);

                var lancamentosDoMes = lancamentos
                    .Where(l => l.Data >= inicioMes &&
                                l.Data < fimMes)
                    .ToList();

                resumo.Meses.Add(
                    cultura.TextInfo.ToTitleCase(
                        inicioMes.ToString("MMM", cultura)));

                resumo.ReceitasPorMes.Add(
                    lancamentosDoMes
                        .Where(l => l.Tipo == "Entrada")
                        .Sum(l => l.Valor));

                resumo.DespesasPorMes.Add(
                    lancamentosDoMes
                        .Where(l => l.Tipo == "Saída")
                        .Sum(l => l.Valor));
            }

            return View(resumo);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}
