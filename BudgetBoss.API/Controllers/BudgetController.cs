using BudgetBoss.Application.DTOs.Requests;
using BudgetBoss.Application.DTOs.Responses;
using BudgetBoss.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BudgetBoss.Controllers;


[ApiController]
[Route("api/budget")]
public class BudgetController(IBudgetService budgetService) : ControllerBase
{

    [HttpPost("create/{workspaceId:guid}/")]
    public async Task<IActionResult> CreateBudget(BudgetRequestDto request, Guid workspaceId)
    {
        var response = await budgetService.CreateBudgetAsync(request, workspaceId);
        
        if(response == null)
            return NotFound();
        
        return Ok(response);
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAllBudgetsAsync(Guid workspaceId)
    {
        var response = await budgetService.GetAllBudgetsAsync(workspaceId);
        return Ok(response);
    }
    
    [HttpGet]
    public async Task<IActionResult> GetBudgetAsync(Guid workspaceId, Guid budgetId)
    {
        var response = await budgetService.GetBudgetAsync(workspaceId, budgetId);
        
        if(response == null)
            return NotFound();
        
        return Ok(response);
    }

    public async Task<IActionResult> GetBudgetByCategoryAndDateAsync(Guid workspaceId, Guid categoryId, DateOnly month)
    {
        var response = await budgetService.GetBudgetByCategoryAndDateAsync(workspaceId, categoryId, month);
        
        if(response == null)
            return NotFound();
        
        return Ok(response);
    }

    public async Task<IActionResult> UpdateBudgetAsync(BudgetRequestDto budgetRequestDto, Guid workspaceId, Guid budgetId)
    {
        var response = await budgetService.UpdateBudgetAsync(budgetRequestDto, workspaceId, budgetId);
        
        if(response == null)
            return NotFound();
        return Ok(response);
        
    }
    
}
