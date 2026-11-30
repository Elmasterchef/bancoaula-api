namespace BancoAula.Api.Models.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Cidade { get; set; }

    public List<Conta> Contas { get; set; } = new();
    public List<Emprestimo> Emprestimos { get; set; } = new();
}
