using System.ComponentModel.DataAnnotations;

namespace MeuBolso.Application.Dashboard.Dtos;

public sealed class DashboardPeriodQuery
{
    DateOnly? StartDate { get; set; }
    DateOnly? EndDate { get; set; }
}

public sealed class MonthlyComparisonQuery
{
    [Range(1, 24, ErrorMessage = "A quantidade de meses deve estar entre 1 e 24.")]
    public int Months { get; set; } = 6;
}

public sealed record DashboardSummaryResponse(
    DateOnly StartDate, 
    DateOnly EndDate, 
    decimal TotalIncome, 
    decimal TotalExpense, 
    decimal Balance);

public sealed record CategoryExpenseResponse(
    Guid CategoryId, 
    string CategoryName, 
    decimal Total, 
    decimal Percentage);

public sealed record MonthlyComparisonResponse(
    string Month, 
    decimal TotalIncome, 
    decimal TotalExpense, 
    decimal Balance);


