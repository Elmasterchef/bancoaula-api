using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Dtos;

// herda os dados do empréstimo e acrescenta as parcelas e os totais
public class EmprestimoDetalheResponse : EmprestimoResponse
{
    public decimal ValorTotal { get; set; }
    public decimal SaldoDevedor { get; set; }
    public List<ParcelaResponse> Parcelas { get; set; }

    public EmprestimoDetalheResponse(Emprestimo emprestimo) : base(emprestimo)
    {
        Parcelas = emprestimo.Parcelas
            .OrderBy(p => p.Numero)
            .Select(ParcelaResponse.De)
            .ToList();

        ValorTotal = emprestimo.Parcelas.Sum(p => p.Valor);
        SaldoDevedor = emprestimo.Parcelas
            .Where(p => p.Status == StatusParcela.Pendente)
            .Sum(p => p.Valor);
    }
}
