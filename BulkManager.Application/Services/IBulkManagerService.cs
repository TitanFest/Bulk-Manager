using BulkManager.Application.DTOs;
using BulkManager.Domain.Entities;

namespace BulkManager.Application.Services;

public interface IBulkManagerService
{
    Task<List<ProductDto>> GetProductsAsync(string? search = null);
    Task<int> SaveProductAsync(ProductDto product);
    Task DeactivateProductAsync(int id);
    Task<List<CustomerDto>> GetCustomersAsync(string? search = null);
    Task<int> SaveCustomerAsync(CustomerDto customer);
    Task<List<SupplierDto>> GetSuppliersAsync(string? search = null);
    Task<int> SaveSupplierAsync(SupplierDto supplier);
    Task<List<SaleDto>> GetSalesAsync(DateTime? from = null, DateTime? to = null);
    Task<int> CreateSaleAsync(SaleDto sale);
    Task<List<PurchaseDto>> GetPurchasesAsync(DateTime? from = null, DateTime? to = null);
    Task<int> CreatePurchaseAsync(PurchaseDto purchase);
    Task<int> SaveExpenseAsync(ExpenseDto expense);
    Task<List<ExpenseDto>> GetExpensesAsync(DateTime? from = null, DateTime? to = null);
    Task<List<CashMovementDto>> GetCashMovementsAsync(DateTime? from = null, DateTime? to = null);
    Task<int> CreateCashAdjustmentAsync(string concept, decimal amount, bool income, string? notes);
    Task<DashboardDto> GetDashboardAsync();
}
