using BudgetBoss.Application.DTOs.Requests;
using BudgetBoss.Application.DTOs.Responses;
using BudgetBoss.Domain.Entities;

namespace BudgetBoss.Application.Interfaces;

public interface IBudgetService
{
    public Task<BudgetResponseDto?> CreateBudgetAsync (BudgetRequestDto budgetRequestDto, Guid workspaceId);
    
    public Task<ICollection<BudgetResponseDto>> GetAllBudgetsAsync(Guid workspaceId);
    
    public Task<BudgetResponseDto?> GetBudgetAsync(Guid workspaceId, Guid budgetId);
    
    public Task<BudgetResponseDto?> GetBudgetByCategoryAndDateAsync(Guid workspaceId, Guid categoryId, DateOnly month);  
    
    public Task<BudgetResponseDto?> UpdateBudgetAsync(BudgetRequestDto budgetRequestDto, Guid workspaceId, Guid budgetId);
    
    public Task<bool> DeleteBudgetAsync(Guid workspaceId, Guid budgetId);
    
}
