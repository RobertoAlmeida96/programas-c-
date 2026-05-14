string mensagemBoasVindas = "Seja bem vindo ao screen sound";

void ExibirMensagemBoasVindas()
{
    Console.WriteLine(@" 
░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░");
    Console.WriteLine(mensagemBoasVindas);
}

void ExibirOpcoesMenu()
{
    Console.WriteLine("\nDigite 1 para registrar uma banda");
    Console.WriteLine("Digite 2 para mostrar uma banda");
    Console.WriteLine("Digite 3 para avaliar uma banda");
    Console.WriteLine("Digite 4 para exibir uma média de uma banda");
    Console.WriteLine("Digite -1 para sair");

    Console.Write("\nDigite sua opção: ");
    string opcaoEscolha = Console.ReadLine()!;
    int opcaoEscolhaNumerica = int.Parse(opcaoEscolha);

   switch(opcaoEscolhaNumerica)
    {
        case 1: Console.WriteLine("Você digitou a opção de número " + opcaoEscolhaNumerica);
            break;
        case 2: Console.WriteLine("Você digitou a opção de número " + opcaoEscolhaNumerica);
            break;
        case 3: Console.WriteLine("Você digitou a opção de número " + opcaoEscolhaNumerica);
            break;
        case 4: Console.WriteLine("Você digitou a opção de número " + opcaoEscolhaNumerica);
            break;
        case -1: Console.WriteLine("Você digitou a opção de número " + opcaoEscolhaNumerica);
            break;
        default: Console.WriteLine("Opção invalida");
            break;
    }
}

ExibirMensagemBoasVindas();
ExibirOpcoesMenu();