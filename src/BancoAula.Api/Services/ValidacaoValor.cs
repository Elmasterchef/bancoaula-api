using BancoAula.Api.Exceptions;

namespace BancoAula.Api.Services;

// Regras comuns para qualquer valor em dinheiro que entra pela API
public static class ValidacaoValor
{
    public const decimal ValorMaximoPorOperacao = 1_000_000m;

    public static void ValidarValorMonetario(decimal valor)
    {
        if (valor <= 0)
            throw new ValidacaoException("O valor deve ser maior que zero.");

        // o banco guarda DECIMAL(12,2), então não aceitamos frações de centavo
        if (decimal.Round(valor, 2) != valor)
            throw new ValidacaoException("O valor deve ter no máximo 2 casas decimais.");

        if (valor > ValorMaximoPorOperacao)
            throw new ValidacaoException($"O valor máximo por operação é R$ {ValorMaximoPorOperacao:N2}.");
    }
}
