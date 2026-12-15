namespace SistemaPagamentos;

public class PagamentoCartao : FormaPagamento
{
    private const decimal Taxa = 0.03m;

    public override string Nome => "Cartão de crédito";

    public override decimal CalcularValorFinal(decimal valor)
        => valor + (valor * Taxa);
}
