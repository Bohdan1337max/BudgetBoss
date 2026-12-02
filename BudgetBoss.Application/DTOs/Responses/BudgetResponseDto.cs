namespace BudgetBoss.Application.DTOs.Responses;

public class BudgetResponseDto
{
    public Guid Id { get; set; }
    
    public DateOnly Date { get; set; }

    public decimal LimitAmount { get; set; }
    
    public decimal Remaining  { get; set; }
    
    public CategoryResponseDto? Category { get; set; }
}
