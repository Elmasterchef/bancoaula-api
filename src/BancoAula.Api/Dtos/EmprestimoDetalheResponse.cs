using System.Text.Json.Serialization;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Dtos;

// herda os dados do empréstimo e acrescenta as parcelas e os totais
public class EmprestimoDetalheResponse : EmprestimoResponse
{
    // JsonPropertyOrder joga esses campos para o fim do JSON, depois dos dados do empréstimo
    [JsonPropertyOrder(1)]
    public decimal ValorTotal { get; set; }

    [JsonPropertyOrder(1)]
    public decimal SaldoDevedor { get; set; }

    [JsonPropertyOrder(2)]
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
