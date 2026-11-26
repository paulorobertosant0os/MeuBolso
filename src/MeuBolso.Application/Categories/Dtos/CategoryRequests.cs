using System.ComponentModel.DataAnnotations;
using MeuBolso.Domain.Transactions;

namespace MeuBolso.Application.Categories.Dtos;

public sealed class CategoryRequests
{
    [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "O nome da categoria deve ter entre 2 e 60 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "O tipo da categoria é obrigatório")]
    [EnumDataType(typeof(TransactionType), ErrorMessage = "Tipo de categoria inválido.")]
    public TransactionType Type { get; set; }
}

public sealed class UpdateCategoryRequests
{
    [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "O nome da categoria deve ter entre 2 e 60 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "O tipo de categoria é obrigatório.")]
    [EnumDataType(typeof(TransactionType), ErrorMessage = "Tipo de categoria inválido.")]
    public TransactionType Type { get; set; }
}

