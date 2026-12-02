namespace BudgetBoss.Application.DTOs.Requests;

public class BudgetRequestDto
{
    public DateTime Date { get; set; }

    public decimal LimitAmount { get; set; }

    public Guid CategoryId { get; set; }
}
