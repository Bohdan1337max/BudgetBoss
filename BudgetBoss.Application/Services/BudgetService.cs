using AutoMapper;
using BudgetBoss.Application.DTOs.Requests;
using BudgetBoss.Application.DTOs.Responses;
using BudgetBoss.Application.Interfaces;
using BudgetBoss.Domain.Entities;

namespace BudgetBoss.Application.Services;

public class BudgetService(IBudgetRepository budgetRepository, ITransactionService transactionService, IMapper mapper) : IBudgetService
{
    private readonly IMapper _mapper;
    private readonly IBudgetRepository _budgetRepository;
    private readonly ITransactionService _transactionService;
    
    
    public async Task<BudgetResponseDto?> CreateBudgetAsync(BudgetRequestDto budgetRequestDto, Guid workspaceId)
    {
        var request = _mapper.Map<BudgetRequestDto,Budget>(budgetRequestDto);
        request.WorkspaceId = workspaceId;
        
        var response = await this._budgetRepository.AddBudgetAsync(request);

        if (response == null)
            return null;
        
        return _mapper.Map<Budget,BudgetResponseDto>(response);
    }

    public async Task<ICollection<BudgetResponseDto>> GetAllBudgetsAsync(Guid workspaceId)
    {
        var response = _mapper.Map<ICollection<Budget>,ICollection<BudgetResponseDto>>(await _budgetRepository.GetAllBudgetsAsync(workspaceId));

        return response;
    }

    public async Task<BudgetResponseDto?> GetBudgetAsync(Guid workspaceId, Guid budgetId)
    {
        var response = await this._budgetRepository.GetBudgetByIdAsync(workspaceId, budgetId);
        
        if (response == null)
            return null;
        return _mapper.Map<Budget,BudgetResponseDto>(response);
    }

    public async Task<BudgetResponseDto?> GetBudgetByCategoryAndDateAsync(Guid workspaceId, Guid categoryId, DateOnly month)
    {
       var budgetById = await _budgetRepository.GetBudgetByCategoryIdAsync(workspaceId, categoryId);
       
       if (budgetById == null)
           return null;
       
       var totalSpentByMonth = await _transactionService.GetTotalSpentAsync(workspaceId, budgetById.Id, month);
           
       var response = _mapper.Map<Budget,BudgetResponseDto>(budgetById);
       
       response.Remaining =  totalSpentByMonth - response.LimitAmount;
       
       return response;
    }

    public async Task<BudgetResponseDto?> UpdateBudgetAsync(BudgetRequestDto budgetRequestDto, Guid workspaceId, Guid budgetId)
    {
        var request = _mapper.Map<BudgetRequestDto,Budget>(budgetRequestDto);
        
        request.WorkspaceId = workspaceId;
        request.Id = budgetId;

        var updatedBudget = await _budgetRepository.UpdateBudgetAsync(request);
        
        if(updatedBudget  == null)
            return null;

        var response = _mapper.Map<Budget,BudgetResponseDto>(updatedBudget);
        
        return response;
    }

    public async Task<bool> DeleteBudgetAsync(Guid workspaceId, Guid budgetId)
    {
        var response = await _budgetRepository.DeleteBudgetAsync(workspaceId, budgetId);
        
        return response;
    }
}
