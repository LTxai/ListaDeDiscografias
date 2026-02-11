using Discografias.Services;
namespace Discografias.UI;



public class Menu
{
    private readonly BandaService bandaService;

    private string mensagemDeBoasVindas = "Boas vindas ao projeto de Discografias do Txai";
    private string projectLogo = @"
    ─╔╦╦═╗──────────╔═╦╗──╔═╗
    ╔╝╠╣═╬═╦═╦═╦╦╦═╗║═╬╬═╗║═╣
    ║╬║╠═║═╣╬║╬║╔╣╬╚╣╔╣║╬╚╬═║
    ╚═╩╩═╩═╩═╬╗╠╝╚══╩╝╚╩══╩═╝
    ─────────╚═╝";

    public void ExibirLogo()
    {
        Console.WriteLine(projectLogo);
        Console.WriteLine(mensagemDeBoasVindas);
    }


    public Menu (BandaService bandaService)
    {
        this.bandaService = bandaService;
    }

    public void ExibirMenu()
    {
        ExibirLogo();


        Console.WriteLine("\nEscolha uma opção: ");

        Console.WriteLine("\n1 - Registrar banda");
        Console.WriteLine("2 - Avaliar Discografia");
        Console.WriteLine("3 - Listar bandas");
        Console.WriteLine("0 - Sair \n");

        int opcaoEscolhida = int.Parse(Console.ReadLine()!);

        switch (opcaoEscolhida)
        {
            case 1:
                RegistrarBanda();
                break;
            case 2:
                AvaliarDiscografia();
                break;
            case 3:
                ExibirListaDeBandas();
                break;
            case 0:
                Console.WriteLine("Fechando o programa...");
                break;
            default:
                Console.WriteLine("Opção inválida, tente novamente.");
                break;

        }
    }

    void RegistrarBanda()
    {
        Console.Clear();
        Console.WriteLine("Registro de bandas");
        Console.Write("Digite o nome da banda que deseja registrar: ");

        string nomeDaBanda = Console.ReadLine()!;

        bandaService.RegistrarBanda(nomeDaBanda);

        Console.WriteLine($"A banda {nomeDaBanda} foi registrada com sucesso.\nAgora sua lista de bandas está com {bandaService.QuantidadeDeBandas()} bandas. \nO que deseja fazer a seguir?");

        Console.WriteLine("\n1 - Registrar outra banda");
        Console.WriteLine("2 - Voltar para o menu");

        int opcaoEscolhida = int.Parse(Console.ReadLine()!);

        if (opcaoEscolhida == 1)
        {
            RegistrarBanda();
        }
        else
        {
            VoltarParaMenu();
        }
    }

    void ExibirListaDeBandas()
    {
        foreach (var banda in bandaService.ExibirBandas())
        {
            Console.WriteLine(banda.Nome);
        }
        VoltarParaMenu();
    }


    void AvaliarDiscografia()
    {
        Console.Write("Digite o nome da banda que deseja avaliar:");
        string nomeDaBanda = Console.ReadLine()!;
        Console.Write($"Após ouvir a discografia completa da banda ${nomeDaBanda}, qual nota você acha que ela merece?");
        int nota = int.Parse(Console.ReadLine()!);
        if(!bandaService.AvaliarBanda(nomeDaBanda, nota))
        {
            Console.WriteLine("Banda não encontrada, tente novamente.");
            AvaliarDiscografia();
        }
        else
        {
            Console.WriteLine($"A banda {nomeDaBanda} recebeu a nota {nota} com sucesso.");
            VoltarParaMenu();
        }
    }

    public void VoltarParaMenu()
    {
        Console.WriteLine("Voltando para o menu, aguarde...");
        Thread.Sleep(2000);
        Console.Clear();
        ExibirMenu();
    }
}