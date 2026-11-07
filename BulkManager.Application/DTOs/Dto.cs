using BulkManager.Domain.Entities;
namespace BulkManager.Application.DTOs;

public record ProductDto(int Id, string Code, string Name, string Category, string Size, string Color, decimal SalePrice, decimal LastCost, int Stock, int MinimumStock, bool Active, int? DefaultSupplierId);
public record CustomerDto(int Id, string Name, string Phone, string Notes, decimal Debt);
public record SupplierDto(int Id, string Name, string Phone, string Contact, string Notes);
public record SaleLineDto(int ProductId, int Quantity, decimal UnitPrice, decimal UnitCost);
public record SaleDto(int? Id, DateTime Date, int? CustomerId, string? CustomerName, PaymentMethod PaymentMethod, decimal Total, decimal AmountPaid, decimal Balance, string Notes, List<SaleLineDto> Lines);
public record PurchaseLineDto(int ProductId, int Quantity, decimal UnitCost);
public record PurchaseDto(int? Id, DateTime Date, int SupplierId, string? SupplierName, PaymentMethod PaymentMethod, decimal Total, string Notes, List<PurchaseLineDto> Lines);
public record ExpenseDto(int? Id, DateTime Date, string Concept, string Category, decimal Amount, PaymentMethod PaymentMethod, string Notes);
public record CashMovementDto(int Id, DateTime Date, CashMovementType Type, string Concept, decimal Amount, bool IsIncome, string? Reference, string? Notes);
public record DashboardDto(decimal SalesToday, decimal PurchasesToday, decimal ExpensesMonth, decimal ProfitMonth, decimal Receivables, decimal StockValue, int LowStockProducts, decimal CashBalance, int Products, int Customers, int Suppliers);
