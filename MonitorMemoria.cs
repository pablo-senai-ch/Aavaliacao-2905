using RotinaInteligente.Abstracao;

namespace RotinaInteligente.Rotinas
{
    public class MonitorMemoria : RotinaBase
    {
        public MonitorMemoria() : base("Monitor de Memória") { }

        public override void Executar()
        {
            double uso = new Random().NextDouble() * 100;

            Console.WriteLine($"Uso de memória: {uso:F1}%");

            if (uso > 80)
                Console.WriteLine("⚠ ALERTA: memória alta!");
        }

        public override string ObterDescricao()
        {
            return "Monitora uso de memória";
        }
    }
}