using MeuBolso.Domain.Common;
using MeuBolso.Domain.Exceptions;
using MeuBolso.Domain.Transactions;

namespace MeuBolso.Domain.Categories;

public sealed class Category : Entity
{
    public const int MaxNameLength = 60;
    public string UserId { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string NormalizedName { get; private set; } = string.Empty;
    public TransactionType Type { get; private set; }
    public bool IsDefault { get; private set; }
    public ICollection<Transaction> Transactions { get; private set; } = new List<Transaction>();

    private Category()
    {
        // Construtor exigido pelo Entity Framework Core.
    }

    public Category(string userId, string name, TransactionType type, bool isDefault = false)
    {
        if (string.IsNullOrWhiteSpace(UserId))
        {
            throw new DomainException("Tipo de categoria inválido.");
        }

        if (!Enum.IsDefined(type))
        {
            throw new DomainException("Tipo de categoria inválido.");
        }

        UserId = userId;
        IsDefault = isDefault;
        Type = type;
        Rename(name);
    }
    private void Rename(string name)
    {
        var normalized = NormalizeName(name);

        if (normalized.Length > MaxNameLength)
        {
            throw new DomainException($"O nome da categoria deve ter no máximo {MaxNameLength} caracteres.");
        }

        Name = normalized;
        NormalizedName = normalized.ToUpperInvariant();
    }
    public void ChangeType(TransactionType type)
    {
        if (!Enum.IsDefined(type))
        {
            throw new DomainException("Tipo de categoria inválido.");
        }
        if (Type == type)
        {
            return;
        }

        Type = type;
    }
    public static string NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("O nome da categoria é obrigatório");
        }

        return string.Join(' ', name.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }
}
