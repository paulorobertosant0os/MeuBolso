using MeuBolso.Domain.Categories;
using MeuBolso.Domain.Transactions;

namespace MeuBolso.Application.Categories.Dtos;

public sealed record CategoryResponse(
    Guid Id, 
    string Name, 
    TransactionType Type, 
    bool IsDefault, 
    DateTime CreatedAtUtc, 
    DateTime? UptadedAtUtc)
{
    public static CategoryResponse FromEntity(Category category) => new(
        category.Id,
        category.Name,
        category.Type,
        category.IsDefault,
        category.CreatedAt,
        category.UpdatedAt);    
}
