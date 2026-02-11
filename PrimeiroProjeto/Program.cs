// Screen Sound
string mensagemDeBoasVindas = "Boas vindas ao projeto de Discografias do Txai";
string projectLogo = @"
─╔╦╦═╗──────────╔═╦╗──╔═╗
╔╝╠╣═╬═╦═╦═╦╦╦═╗║═╬╬═╗║═╣
║╬║╠═║═╣╬║╬║╔╣╬╚╣╔╣║╬╚╬═║
╚═╩╩═╩═╩═╬╗╠╝╚══╩╝╚╩══╩═╝
─────────╚═╝";

Dictionary<string, int> listaDeBandas = new Dictionary<string, int>();


void ExibirLogo()
{
    Console.WriteLine(projectLogo);
    Console.WriteLine(mensagemDeBoasVindas);
}

void ExibirMenu()
{
    ExibirLogo();


    Console.WriteLine("\nEscolha uma opção: ");

    Console.WriteLine("\n1 - Registrar banda");
    Console.WriteLine("2 - Avaliar Discografia");
    Console.WriteLine("3 - Listar bandas");
    Console.WriteLine("0 - Sair \n");

    int opcaoEscolhida = int.Parse(Console.ReadLine()!);

switch(opcaoEscolhida)
    {
        case 1: RegistrarBanda();
            break;
        case 2: AvaliarDiscografia();
            break;
        case 3: ExibirListaDeBandas();
            break;
        case 0:
            Console.WriteLine("Fechando o programa...");
            break;
        default: Console.WriteLine("Opção inválida, tente novamente.");
            break;

    }
}

void RegistrarBanda()
{
    Console.Clear();
    Console.WriteLine("Registro de bandas");
    Console.Write("Digite o nome da banda que deseja registrar: ");

    string nomeDaBanda = Console.ReadLine()!;

    listaDeBandas.Add(nomeDaBanda, new int());

    Console.WriteLine($"A banda {nomeDaBanda} foi registrada com sucesso.\nAgora sua lista de bandas está com {listaDeBandas.Count} bandas. \nO que deseja fazer a seguir?");

    Console.WriteLine("\n1 - Registrar outra banda");
    Console.WriteLine("2 - Voltar para o menu");

    int opcaoEscolhida = int.Parse(Console.ReadLine()!);

    if (opcaoEscolhida == 1)
    {
        RegistrarBanda();
    } else
    {
        VoltarParaMenu();
    }
}

void ExibirListaDeBandas()
{
    foreach (var banda in listaDeBandas.Keys)
    {
        Console.WriteLine(banda);
    }
    VoltarParaMenu();
}

void VoltarParaMenu()
{
    Console.WriteLine("Voltando para o menu, aguarde...");
    Thread.Sleep(2000);
    Console.Clear();
    ExibirMenu();
}

void AvaliarDiscografia()
{
    Console.Write("Digite o nome da banda que deseja avaliar:");
    string nomeDaBanda = Console.ReadLine()!;
    if (listaDeBandas.ContainsKey(nomeDaBanda))
    {
        Console.Write($"Após ouvir a discografia completa da banda ${nomeDaBanda}, qual nota você acha que ela merece?");
        int nota = int.Parse(Console.ReadLine()!);
        listaDeBandas[nomeDaBanda] = nota;

        Console.WriteLine($"\nA nota {nota} foi atribuída com sucesso para a banda {nomeDaBanda}");
    } else
    {
        Console.WriteLine($"A banda ${nomeDaBanda} não foi encontrada na lista de bandas. Por favor, escolha outra");
        VoltarParaMenu();
    }
}

ExibirMenu();