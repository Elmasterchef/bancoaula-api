namespace BancoAula.Api.Exceptions;

public class SaldoInsuficienteException : RegraNegocioException
{
    public SaldoInsuficienteException()
        : base("Saldo insuficiente.")
    {
    }
}
