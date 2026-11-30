namespace BancoAula.Api.Dtos;

// retorno do registro de compra: a compra gravada e quanto sobrou de limite
public class RegistroCompraResponse
{
    public CompraResponse Compra { get; set; } = null!;
    public decimal LimiteDisponivel { get; set; }
}
