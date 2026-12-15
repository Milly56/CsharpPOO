namespace SistemaPagamentos;

public enum SituacaoVenda
{
    Pendente,
    Pago
}

public class Venda
{
    public int Numero { get; }
    public Cliente Cliente { get; }
    public decimal ValorCompra { get; }

    public SituacaoVenda Situacao { get; private set; }
    public FormaPagamento? FormaPagamento { get; private set; }
    public decimal? ValorFinal { get; private set; }

    public Venda(int numero, Cliente cliente, decimal valorCompra)
    {
        if (valorCompra <= 0)
            throw new ArgumentException("O valor da venda deve ser maior que zero.");

        Numero = numero;
        Cliente = cliente ?? throw new ArgumentNullException(nameof(cliente));
        ValorCompra = valorCompra;
        Situacao = SituacaoVenda.Pendente;
    }

    // Polimorfismo: funciona com qualquer FormaPagamento, sem if/is
    public void Pagar(FormaPagamento formaPagamento)
    {
        if (Situacao == SituacaoVenda.Pago)
            throw new InvalidOperationException("Esta venda já foi paga.");

        ArgumentNullException.ThrowIfNull(formaPagamento);

        FormaPagamento = formaPagamento;
        ValorFinal = formaPagamento.CalcularValorFinal(ValorCompra);
        Situacao = SituacaoVenda.Pago;
    }
}
