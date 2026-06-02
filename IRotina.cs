using RotinaInteligente.Interfaces;

namespace RotinaInteligente.Abstracao
{
    public abstract class RotinaBase : IRotina
    {
        public string Nome { get; set; }
        public DateTime DataCriacao { get; set; }

        protected RotinaBase(string nome)
        {
            Nome = nome;
            DataCriacao = DateTime.Now;
        }

        public abstract void Executar();

        public virtual void ExibirCabecalho()
        {
            Console.WriteLine($"\n=== {Nome} ===");
            Console.WriteLine($"Criado em: {DataCriacao}");
        }

        public abstract string ObterDescricao();
    }
}