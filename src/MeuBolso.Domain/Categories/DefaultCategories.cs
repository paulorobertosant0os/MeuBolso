using MeuBolso.Domain.Transactions;

namespace MeuBolso.Domain.Categories;

public static class DefaulCategories
{
    public sealed record DefaultCategory(string Name, TransactionType Type);

    public static IReadOnlyList<DefaultCategory> All { get; } = 
    [
        new("Salário", TransactionType.Income),
        new("Freelance", TransactionType.Income),
        new("Investimentos", TransactionType.Income),
        new("Outros Recebimentos", TransactionType.Income),
        new("Moradia", TransactionType.Expense),
        new("Alimentação", TransactionType.Expense),
        new("Transporte", TransactionType.Expense),
        new("Saúde", TransactionType.Expense),
        new("Educação", TransactionType.Expense),
        new("Lazer", TransactionType.Expense),
        new("Outros Gastos", TransactionType.Expense)           
    ];
}
