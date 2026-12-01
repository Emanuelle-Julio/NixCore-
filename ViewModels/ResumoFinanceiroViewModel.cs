namespace NixCore.ViewModels
{
    public class ResumoFinanceiroViewModel
    {
        public decimal TotalReceitas { get; set; }

        public decimal TotalDespesas { get; set; }

        public decimal Saldo { get; set; }

        public List<string> Meses { get; set; } = new();

        public List<decimal> ReceitasPorMes { get; set; } = new();

        public List<decimal> DespesasPorMes { get; set; } = new();
    }
}
