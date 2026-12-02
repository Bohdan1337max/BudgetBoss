using BudgetBoss.Application.Interfaces;
using BudgetBoss.Domain.Entities;
using BudgetBoss.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace BudgetBoss.Infrastructure.Repositories;

public class BudgetRepository(BudgetBossDbContext context) :  IBudgetRepository
{
    
    private readonly BudgetBossDbContext _context =  context;
    
    public async Task<Budget?> AddBudgetAsync(Budget budget)
    {
        await _context.Budgets.AddAsync(budget);
        await _context.SaveChangesAsync();
        
        var response = await _context.Budgets
            .Include(b => b.Category )
            .FirstOrDefaultAsync(b => b.Id == budget.Id);
        
        return response;
        
    }

    public async Task<bool> DeleteBudgetAsync(Guid workspaceId, Guid id)
    {
        var budgetToDelete = await _context.Budgets.FirstOrDefaultAsync(budget => budget.Id == id && budget.WorkspaceId == workspaceId);
        if(budgetToDelete == null)
            return false;
        
        budgetToDelete.DeletedAt = DateTimeOffset.Now;
        await _context.SaveChangesAsync();
        
        return true;  
        
    }

    public async Task<List<Budget>> GetAllBudgetsAsync(Guid workspaceId)
    {
        var budgets = await _context.Budgets.Where(b => b.WorkspaceId == workspaceId)
            .Include(b => b.Category)
            .ToListAsync();
        
        return budgets;
    }

    public async Task<Budget?> GetBudgetByCategoryIdAsync(Guid workspaceId, Guid categoryId)
    {
        var budget = await _context.Budgets.FirstOrDefaultAsync(b => b.CategoryId == categoryId && b.WorkspaceId == workspaceId);

        return budget;
    }

    public async Task<Budget?> GetBudgetByIdAsync(Guid workspaceId, Guid id)
    {
        var budget = await _context.Budgets.FirstOrDefaultAsync(b => b.WorkspaceId == workspaceId && b.Id == id);
        
        return budget;
    }

    public async Task<Budget?> UpdateBudgetAsync(Budget budget)
    {
        var budgetToUpdate = await _context.Budgets.FirstOrDefaultAsync(b =>  b.Id == budget.Id &&  b.WorkspaceId == budget.WorkspaceId);

        if (budgetToUpdate == null)
            return null;
        
        budgetToUpdate.CategoryId = budget.CategoryId;
        budgetToUpdate.Date = budget.Date;
        budgetToUpdate.LimitAmount = budget.LimitAmount;
        
        await _context.SaveChangesAsync();
        
        return budgetToUpdate;

    }
}
