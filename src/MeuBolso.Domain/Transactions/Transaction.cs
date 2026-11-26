using MeuBolso.Domain.Categories;
using MeuBolso.Domain.Common;
using MeuBolso.Domain.Exceptions;

namespace MeuBolso.Domain.Transactions;

public sealed class Transaction : Entity
{
    public const int MaxDescriptionLenght = 200;
    public const decimal MaxAmount = 999_999_999_999.99m;
    public static readonly DateOnly MinDate = new(1900, 1, 1);
    public static readonly DateOnly MaxDate = new(2100, 12, 31);
    public string UserId { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public TransactionType Type { get; private set; }
    public DateOnly Date { get; private set; }
    public Guid CategoryId { get; private set; }
    public Category? Category { get; private set; }

    private Transaction()
    {
        // Construtor exigido pelo Entity Framework Core.
    }

    public Transaction(string userId, string description, decimal amount, TransactionType type, DateOnly date, Guid categoryId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new DomainException("O usuário proprietário do lançamento é obrigatório.");
        }

        if (categoryId == Guid.Empty)
        {
            throw new DomainException("A categoria do lançamento é obrigatória.");
        }

        UserId = userId;
        CategoryId = categoryId;
        SetDescription(description);
        SetAmount(amount);
        SetType(type);
        SetDate(date);
    }

    public void Update(string description, decimal amount, TransactionType type, DateOnly date, Guid categoryId)
    {
        if (categoryId == Guid.Empty)
        {
            throw new DomainException("A categoria do lançamento é obrigatória");
        }

        CategoryId = categoryId;
        SetDescription(description);
        SetAmount(amount);
        SetType(type);
        SetDate(date);
    }

    private void SetDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainException("A descrição do lançamento é obrigatória.");
        }

        var trimmed = description.Trim();

        if (trimmed.Length > MaxDescriptionLenght)
        {
            throw new DomainException($"A descrição deve ter no máximo {MaxDescriptionLenght} caracteres.");
        }
        Description = trimmed;
    }

    private void SetAmount(decimal amount)
    {
        if (amount <= 0)
        {
            throw new DomainException("O valor do lançamento deve ser maior que zero.");
        }

        if (amount > MaxAmount)
        {
            throw new DomainException($"O valor do lançamento deve ser menor ou igual a {MaxAmount:N2}.");
        }

        if (decimal.Round(amount, 2) != amount)
        {
            throw new DomainException("O valor do lançamento deve ter no máximo duas casas decimais.");
        }

        Amount = amount;
    }

    private void SetType(TransactionType type)
    {
        if (!Enum.IsDefined(type))
        {
            throw new DomainException("Tipo de lançamento inválido.");
        }

        Type = type;
    }

    private void SetDate(DateOnly date)
    {
        if (date < MinDate || date > MaxDate)
        {
            throw new DomainException($"A data do lançamento deve estar entre {MinDate:dd/MM/yyyy} e {MaxDate:dd/MM/yyyy}");
        }

        Date = date;
    }

}
