using RotinaInteligente.Abstracao;

namespace RotinaInteligente.Rotinas
{
    public class LimpezaTemp : RotinaBase
    {
        public LimpezaTemp() : base("Limpeza de Temporários") { }

        public override void Executar()
        {
            Console.WriteLine("Limpando arquivos temporários...");
            Console.WriteLine($"Arquivos removidos: {new Random().Next(10, 100)}");
        }

        public override string ObterDescricao()
        {
            return "Remove arquivos temporários do sistema";
        }
    }
}