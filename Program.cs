/* List<string> bandas = new List<string> { "Beatles","Prata", "As Meninas"}; */

using System.Runtime.Serialization;

Dictionary<string, List<int>> bandas = new Dictionary<string, List<int>>();

void MostrarOpcoesMenu() {
    Console.Clear();
    //@ para string literal (verbatim literal)
    Console.WriteLine(@"
███████████████████████████████████████████
█▄─▀█▀─▄█─▄▄─█▄─██─▄█─▄▄▄▄█▄─▄█▄─█─▄█▄─▄▄─█
██─█▄█─██─██─██─██─██▄▄▄▄─██─███─▄▀███─▄█▀█
▀▄▄▄▀▄▄▄▀▄▄▄▄▀▀▄▄▄▄▀▀▄▄▄▄▄▀▄▄▄▀▄▄▀▄▄▀▄▄▄▄▄▀");

    Console.WriteLine("\nBem vindo(a)! O que deseja fazer?\n");
    Console.WriteLine("1 - Registrar banda");
    Console.WriteLine("2 - Ver lista de bandas");
    Console.WriteLine("3 - Avaliar uma banda");
    Console.WriteLine("4 - Ver a média de uma banda");
    Console.WriteLine("0 - Sair");
    Console.Write("\nDigite a sua escolha a seguir: ");
    int escolha = Convert.ToInt32(Console.ReadLine());

    switch (escolha)
    {
        case 1:
            RegistrarBanda();
            break;
        case 2:
            MostrarBandas();
            break;
        case 3:
            AvaliarBanda();
            break;
        case 4:
            MediaNotasBanda();
            break;
        case 0:
            Console.WriteLine("Você saiu.");
            return;
        default:
            Console.WriteLine("Opção inválida.");
            break;
    }

}

void VoltarParaMenu() {
    Console.WriteLine("\nDigite qualquer tecla para voltar ao menu");
    Console.ReadKey();
    MostrarOpcoesMenu();
}

void MostrarTituloOpcao(string titulo) { 
    int numCaracteres = titulo.Length;
    string asteriscos = string.Empty.PadLeft(numCaracteres, '*');
    Console.WriteLine(asteriscos);
    Console.WriteLine(titulo);
    Console.WriteLine($"{asteriscos}\n");
}

void RegistrarBanda() {
    Console.Clear();
    MostrarTituloOpcao("Registro de Banda");
    Console.Write("Digite o nome da banda: ");
    string nomeDaBanda = Console.ReadLine();
    bandas.Add(nomeDaBanda, new List<int> { });
    Console.WriteLine($"A banda {nomeDaBanda} foi registrada com sucesso!");
    VoltarParaMenu();
}

void MostrarBandas() {
    Console.Clear();
    MostrarTituloOpcao("Lista de bandas registradas");
    for (int i = 0; i < bandas.Count; i++) {
        Console.WriteLine($"Banda {i + 1}: {bandas.ElementAt(i).Key}");
    }
    VoltarParaMenu();
}

void AvaliarBanda(){
    Console.Clear();
    MostrarTituloOpcao("Avaliação de banda");

    Console.WriteLine("Digite o nome da banda que você deseja avaliar:");
    string nomeBanda = Console.ReadLine();

    if (bandas.ContainsKey(nomeBanda))
    {
        Console.WriteLine($"Digite a nota da banda {nomeBanda} (inteira, de 0 a 10):");
        int nota = Convert.ToInt32(Console.ReadLine());
        if(nota > -1 && nota < 11)
        {
            bandas[nomeBanda].Add(nota);
            Console.WriteLine($"A nota {nota} para a banda {nomeBanda} foi registrada com sucesso!");
        }
        else
        {
            Console.WriteLine("Nota fora da faixa aceita (não era um número de zero a dez).");
            VoltarParaMenu();
        }
    }
    else
    {
        Console.WriteLine($"A banda {nomeBanda} não foi encontrada.");
    }
    VoltarParaMenu();
}

void MediaNotasBanda() {
    Console.Clear();
    MostrarTituloOpcao("Média das notas da banda");
    Console.WriteLine("Digite o nome da banda que deseja conhecer a média de notas:");
    string nomeBanda = Console.ReadLine();

    if (bandas.ContainsKey(nomeBanda))
    {
        int media = 0;

        foreach (int nota in bandas[nomeBanda])
        {
            media += nota;
        }
        Console.WriteLine($"A média de notas da banda {nomeBanda} é {media / bandas[nomeBanda].Count}.");
    }
    else
    {
        Console.WriteLine($"A banda {nomeBanda} não foi encontrada.");
    }
    VoltarParaMenu();
}

MostrarOpcoesMenu();

