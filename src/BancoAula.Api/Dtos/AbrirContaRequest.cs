using System.ComponentModel.DataAnnotations;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Dtos;

public class AbrirContaRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Informe um cliente válido.")]
    public int ClienteId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Informe uma agência válida.")]
    public int AgenciaId { get; set; }

    [Required(ErrorMessage = "O tipo da conta é obrigatório (Corrente, Poupanca ou Salario).")]
    [EnumDataType(typeof(TipoConta), ErrorMessage = "Tipo de conta inválido.")]
    public TipoConta? Tipo { get; set; }

    [Required(ErrorMessage = "O número da conta é obrigatório.")]
    [StringLength(20, ErrorMessage = "O número deve ter no máximo 20 caracteres.")]
    public string Numero { get; set; } = string.Empty;
}
