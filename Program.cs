using RotinaInteligente.Interfaces;
using RotinaInteligente.Rotinas;

List<IRotina> rotinas = new List<IRotina>
{
    new LimpezaTemp(),
    new MonitorMemoria(),
    new BackupRotina(),
    new OrganizadorArquivos(),
    new DiagnosticoSistema()
};

while (true)
{
    Console.WriteLine("\n===== MENU =====");
    Console.WriteLine("1 - Limpeza");
    Console.WriteLine("2 - Memória");
    Console.WriteLine("3 - Backup");
    Console.WriteLine("4 - Organizar");
    Console.WriteLine("5 - Diagnóstico");
    Console.WriteLine("6 - Executar Todas");
    Console.WriteLine("0 - Sair");

    Console.Write("Escolha: ");
    
    if (!int.TryParse(Console.ReadLine(), out int op))
    {
        Console.WriteLine("Digite um número válido!");
        continue;
    }

    switch (op)
    {
        case 1:
            rotinas[0].Executar();
            break;

        case 2:
            rotinas[1].Executar();
            break;

        case 3:
            rotinas[2].Executar();
            break;

        case 4:
            rotinas[3].Executar();
            break;

        case 5:
            rotinas[4].Executar();
            break;

        case 6:
            foreach (var r in rotinas)
                r.Executar();
            break;

        case 0:
            return;
    }
}