
List<Funcionario> ListaCadastros = new List<Funcionario>();

int codSelecao = 0;
void Main()
{
    while (codSelecao != 7)
    {
        Console.WriteLine("Cami Serviços de RH");
        Console.WriteLine("-------------------");
        Console.WriteLine("Você deseja...");
        Console.WriteLine("1 - Cadastrar funcionário");
        Console.WriteLine("2 - Visualizar lista de funcionários");
        Console.WriteLine("3 - Consultar funcionário");
        Console.WriteLine("4 - Alterar dados do funcionário");
        Console.WriteLine("5 - Deletar funcionário");
        Console.WriteLine("6 - Relatório Geral");
        Console.WriteLine("7 - Sair");

        codSelecao = 0;

        while (codSelecao < 1 || codSelecao > 7)
        {
            Console.Write("Digite o código da opção desejada: ");
            int.TryParse(Console.ReadLine(), out codSelecao);

            if (codSelecao < 1 || codSelecao > 7)
                Console.WriteLine("\nOpção invalida");
        }
        Console.WriteLine();

        switch (codSelecao)
        {
            case 1:
                AdicionarFuncionario();
                break;
            case 2:
                ListarFuncionarios();
                break;
            case 3:
                ConsultarFuncionario();
                break;
            case 4:
                AlterarFuncionario();
                break;
            case 5:
                DeletarFuncionario();
                break;
            case 6:
                RelatorioGeral();
                break;
            case 7:
                Console.WriteLine("Até a próxima!!");
                break;
        }

        if (codSelecao != 7)
        {
            Console.WriteLine("\nDigite qualquer tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
        }
    }

}


void AdicionarFuncionario()
{
    Console.Write("Nome: ");
    string nome = Console.ReadLine();
    string nomeValidado = ValidaRespostaStr(nome);


    Console.Write("Idade: ");
    int.TryParse(Console.ReadLine(), out int idade);
    int idadeValidado = ValidaRespostaInt(idade);

    Console.Write("salario: ");
    decimal.TryParse(Console.ReadLine(), out decimal salario);
    decimal salarioValidado = ValidaRespostaDecimal(salario);


    Console.Write("Cargo: ");
    string cargo = Console.ReadLine();
    string cargoValidado = ValidaRespostaStr(cargo);


    Funcionario novoFuncionario = new Funcionario();
    novoFuncionario.id = ListaCadastros.Count + 1;
    novoFuncionario.nome = nomeValidado;
    novoFuncionario.idade = idadeValidado;
    novoFuncionario.salario = salarioValidado;
    novoFuncionario.cargo = cargoValidado;

    ListaCadastros.Add(novoFuncionario);

    Console.WriteLine("\nFuncionário adicionado");
}

void ListarFuncionarios()
{
    int contador = 0;
    foreach (Funcionario cadastroAtual in ListaCadastros)
    {
        contador++;
        Console.WriteLine($"{cadastroAtual.id}. {cadastroAtual.nome}");
    }

    if (ListaCadastros.Count == 0)
        Console.WriteLine("Estamos sem funcionários :(");
}

void ConsultarFuncionario()
{
    Console.Write("Digite o código do funcionário: ");
    int.TryParse(Console.ReadLine(), out int buscaFuncionario);
    bool funcionarioExistente = false;

    foreach (Funcionario cadastroAtual in ListaCadastros)
    {
        if (cadastroAtual.id == buscaFuncionario)
        {
            funcionarioExistente = true;
            Console.WriteLine("Funcionário encontrado ");
            Console.WriteLine($"Nome: {cadastroAtual.nome}");
            Console.WriteLine($"Idade: {cadastroAtual.idade}");
            Console.WriteLine($"Salario: {cadastroAtual.salario}");
            Console.WriteLine($"Cargo: {cadastroAtual.cargo}");
        }
    }
    if (funcionarioExistente == false)
        Console.WriteLine("Funcionário não existente ");
}

void AlterarFuncionario()
{
    Console.Write("Digite o código do funcionário para alterar: ");
    int.TryParse(Console.ReadLine(), out int buscaFuncionario);
    bool funcionarioExistente = false;

    int indice = 0;
    foreach (Funcionario CadastroAtual in ListaCadastros)
    {
        if (CadastroAtual.id == buscaFuncionario)
        {
            funcionarioExistente = true;
            Console.Write($"Nome anterior: {CadastroAtual.nome} | Novo nome: ");
            string novoNome = Console.ReadLine();
            string nomeValidado = ValidaRespostaStr(novoNome);

            Console.Write($"Idade anterior: {CadastroAtual.idade} | Nova idade: ");
            int.TryParse(Console.ReadLine(), out int novaIdade);
            int idadeValidado = ValidaRespostaInt(novaIdade);

            Console.Write($"Salario anterior: {CadastroAtual.salario} | Novo salário: ");
            decimal.TryParse(Console.ReadLine(), out decimal novoSalario);
            decimal salarioValidado = ValidaRespostaDecimal(novoSalario);

            Console.Write($"Cargo anterior: {CadastroAtual.cargo} | Novo cargo: ");
            string novoCargo = Console.ReadLine();
            string cargoValidado = ValidaRespostaStr(novoCargo);

            ListaCadastros[indice].nome = nomeValidado;
            ListaCadastros[indice].idade = idadeValidado;
            ListaCadastros[indice].salario = salarioValidado;
            ListaCadastros[indice].cargo = cargoValidado;

            Console.WriteLine("Informações Atualizadas");

            break;
        }
        indice++;
    }
    if (funcionarioExistente == false)
        Console.WriteLine("Funcionário não existente ");


}

void DeletarFuncionario()
{
    Console.Write("Digite o código do funcionário para deletar: ");
    int.TryParse(Console.ReadLine(), out int buscaFuncionario);
    bool funcionarioExistente = false;

    int indice = 0;

    foreach (Funcionario cadastroAtual in ListaCadastros)
    {
        if (cadastroAtual.id == buscaFuncionario)
        {
            funcionarioExistente = true;

            Console.Write("Tem certeza que deseja excluir ? \n1 - Sim | 2 - Não: ");
            int.TryParse(Console.ReadLine(), out int confirmaExcluir);
            if (confirmaExcluir == 1)
            {
                ListaCadastros.RemoveAt(indice);
                Console.WriteLine("Funcionário Removido!");
            }
            else if (confirmaExcluir == 2)
                Console.WriteLine("Operação Cancelada!");
            else
                Console.WriteLine("Operação invalida");

            break;
        }
        indice++;
    }
    if (funcionarioExistente == false)
        Console.WriteLine("Funcionário não existente ");

}

string ValidaRespostaStr(string resposta)
{
    while (true)
    {
        //int contagem = nome.Length;
        if (resposta.Length == 0)
        {
            Console.Write("Digite algo valido: ");
            resposta = Console.ReadLine();

        }
        else
            break;
    }
    return resposta;
}

int ValidaRespostaInt(int resposta)
{
    while (true)
    {
        if (resposta <= 0)
        {
            Console.Write("Digite uma idade maior que 0: ");
            int.TryParse(Console.ReadLine(), out resposta);
        }
        else
            break;
    }
    return resposta;
}

decimal ValidaRespostaDecimal(decimal resposta)
{
    while (true)
    {
        if (resposta <= 0)
        {
            Console.Write("Digite um salário maior que 0: ");
            decimal.TryParse(Console.ReadLine(), out resposta);
        }
        else
            break;
    }
    return resposta;
}

void RelatorioGeral()
{
    Console.WriteLine();
    Console.WriteLine($"Quantidade funcionários: {ListaCadastros.Count}");

    var maiorSalario = MaiorSalario();

    Console.WriteLine($"Maior salário: {maiorSalario.salario}");

    decimal menorSalario = MenorSalario();
    Console.WriteLine($"Menor salário: {menorSalario}");

    decimal mediaSalarial = MediaSalarial();
    Console.WriteLine($"Média salárial: {mediaSalarial.ToString("N2")}");

    if (maiorSalario.nome == "")
    {
        Console.WriteLine($"Quem tem o maior salario: ninguém");
        Console.WriteLine("Estamos sem funcionários :( \n");
    } 
    else
        Console.WriteLine($"Quem tem o maior salario: {maiorSalario.nome} \n");
    
}

(decimal salario, string nome) MaiorSalario()
{
    decimal maiorSalario = 0;
    string nomeMaiorSalario = ""; 
    foreach (Funcionario CadastroAtual in ListaCadastros)
    {
        if (CadastroAtual.salario > maiorSalario)
        {
            maiorSalario = CadastroAtual.salario;
            nomeMaiorSalario = CadastroAtual.nome;
        }
            
    }
    return (maiorSalario, nomeMaiorSalario);
}

decimal MenorSalario()
{
    var menorSalario = MaiorSalario();
    foreach(Funcionario CadastroAtual in ListaCadastros)
    {
        if (CadastroAtual.salario < menorSalario.salario)
            menorSalario.salario = CadastroAtual.salario;
    }
    return menorSalario.salario;
}

decimal MediaSalarial()
{
    decimal somaRegistros = 0;
    decimal calculaMedia = 0;
    foreach (Funcionario CadastroAtual in ListaCadastros)
    {
        somaRegistros += CadastroAtual.salario;
    }
    if (ListaCadastros.Count > 0)
    {
        calculaMedia = somaRegistros / ListaCadastros.Count;
    }
        

    return calculaMedia;
}

Main();

public class Funcionario
{
    public int id { get; set; }
    public string nome { get; set; }
    public int idade { get; set; }
    public decimal salario { get; set; }
    public string cargo { get; set; }
}