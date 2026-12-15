using System.Globalization;
using SistemaPagamentos;

var cultura = new CultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.CurrentCulture = cultura;

var vendas = new List<Venda>();
int opcao;

do
{
    Console.WriteLine();
    Console.WriteLine("================================");
    Console.WriteLine("SISTEMA DE VENDAS");
    Console.WriteLine("================================");
    Console.WriteLine("1 - Cadastrar venda");
    Console.WriteLine("2 - Listar vendas");
    Console.WriteLine("3 - Realizar pagamento");
    Console.WriteLine("0 - Sair");
    Console.WriteLine("================================");
    Console.Write("Opção: ");

    if (!int.TryParse(Console.ReadLine(), out opcao))
        opcao = -1;

    switch (opcao)
    {
        case 1: CadastrarVenda(); break;
        case 2: ListarVendas(); break;
        case 3: RealizarPagamento(); break;
        case 0: Console.WriteLine("Encerrando..."); break;
        default: Console.WriteLine("Opção inválida!"); break;
    }
} while (opcao != 0);

void CadastrarVenda()
{
    try
    {
        Console.Write("Número da venda: ");
        if (!int.TryParse(Console.ReadLine(), out int numero))
        {
            Console.WriteLine("Número inválido.");
            return;
        }

        if (vendas.Any(v => v.Numero == numero))
        {
            Console.WriteLine("Já existe uma venda com esse número.");
            return;
        }

        Console.Write("Nome do cliente: ");
        string nome = Console.ReadLine() ?? "";

        Console.Write("CPF: ");
        string cpf = Console.ReadLine() ?? "";

        Console.Write("Valor da compra: ");
        if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, cultura, out decimal valor))
        {
            Console.WriteLine("Valor inválido.");
            return;
        }

        var venda = new Venda(numero, new Cliente(nome, cpf), valor);
        vendas.Add(venda);

        Console.WriteLine("Venda cadastrada com sucesso!");
        Console.WriteLine($"Situação: {venda.Situacao}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
    }
}

void ListarVendas()
{
    if (vendas.Count == 0)
    {
        Console.WriteLine("Nenhuma venda cadastrada.");
        return;
    }

    foreach (var venda in vendas)
    {
        Console.WriteLine();
        Console.WriteLine($"Venda: {venda.Numero}");
        Console.WriteLine($"Cliente: {venda.Cliente.Nome}");
        Console.WriteLine($"Valor original: {venda.ValorCompra:C2}");
        Console.WriteLine($"Situação: {venda.Situacao}");

        if (venda.Situacao == SituacaoVenda.Pago)
        {
            Console.WriteLine($"Forma de pagamento: {venda.FormaPagamento!.Nome}");
            Console.WriteLine($"Valor final: {venda.ValorFinal:C2}");
        }
    }
}

void RealizarPagamento()
{
    Console.Write("Número da venda: ");
    if (!int.TryParse(Console.ReadLine(), out int numero))
    {
        Console.WriteLine("Número inválido.");
        return;
    }

    var venda = vendas.FirstOrDefault(v => v.Numero == numero);
    if (venda is null)
    {
        Console.WriteLine("Venda não encontrada.");
        return;
    }

    if (venda.Situacao == SituacaoVenda.Pago)
    {
        Console.WriteLine("Esta venda já foi paga.");
        return;
    }

    Console.WriteLine("Escolha a forma de pagamento:");
    Console.WriteLine("1 - PIX");
    Console.WriteLine("2 - Cartão de crédito");
    Console.WriteLine("3 - Dinheiro");
    Console.Write("Opção: ");

    FormaPagamento? formaPagamento = Console.ReadLine() switch
    {
        "1" => new PagamentoPix(),
        "2" => new PagamentoCartao(),
        "3" => new PagamentoDinheiro(),
        _ => null
    };

    if (formaPagamento is null)
    {
        Console.WriteLine("Forma de pagamento inválida.");
        return;
    }

    try
    {
        venda.Pagar(formaPagamento);

        Console.WriteLine($"Valor original: {venda.ValorCompra:C2}");
        Console.WriteLine($"Forma de pagamento: {venda.FormaPagamento!.Nome}");
        Console.WriteLine($"Valor final: {venda.ValorFinal:C2}");
        Console.WriteLine("Pagamento realizado com sucesso.");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
    }
}