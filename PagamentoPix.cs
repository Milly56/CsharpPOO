namespace SistemaPagamentos;

public class PagamentoPix : FormaPagamento
{
    private const decimal Desconto = 0.05m;

    public override string Nome => "PIX";

    public override decimal CalcularValorFinal(decimal valor)
        => valor - (valor * Desconto);
}
