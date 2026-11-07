using BulkManager.Application.DTOs;
using BulkManager.Application.Services;
using BulkManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Infrastructure;

public class BulkManagerService : IBulkManagerService
{
    public async Task<List<ProductDto>> GetProductsAsync(string? search = null)
    {
        await using var db = BulkManagerDb.CreateContext();
        var q = db.Products.AsNoTracking().Include(x => x.DefaultSupplier).Where(x => x.Active);
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(x => x.Name.Contains(search) || x.Code.Contains(search) || x.Category.Contains(search));
        return await q.OrderBy(x => x.Name).Select(x => new ProductDto(x.Id, x.Code, x.Name, x.Category, x.Size, x.Color, x.SalePrice, x.LastCost, x.Stock, x.MinimumStock, x.Active, x.DefaultSupplierId)).ToListAsync();
    }

    public async Task<int> SaveProductAsync(ProductDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Code) || string.IsNullOrWhiteSpace(dto.Name)) throw new InvalidOperationException("Código y nombre son obligatorios.");
        if (dto.SalePrice < 0 || dto.LastCost < 0 || dto.Stock < 0) throw new InvalidOperationException("Los valores no pueden ser negativos.");
        await using var db = BulkManagerDb.CreateContext();
        Product? entity = dto.Id == 0 ? null : await db.Products.FindAsync(dto.Id);
        if (entity == null) { entity = new Product(); db.Products.Add(entity); }
        entity.Code = dto.Code.Trim(); entity.Name = dto.Name.Trim(); entity.Category = dto.Category.Trim(); entity.Size = dto.Size.Trim(); entity.Color = dto.Color.Trim();
        entity.SalePrice = dto.SalePrice; entity.LastCost = dto.LastCost; entity.Stock = dto.Stock; entity.MinimumStock = dto.MinimumStock; entity.Active = dto.Active; entity.DefaultSupplierId = dto.DefaultSupplierId;
        await db.SaveChangesAsync(); return entity.Id;
    }

    public async Task DeactivateProductAsync(int id)
    {
        await using var db = BulkManagerDb.CreateContext();
        var entity = await db.Products.FindAsync(id) ?? throw new InvalidOperationException("Producto no encontrado.");
        entity.Active = false; await db.SaveChangesAsync();
    }

    public async Task<List<CustomerDto>> GetCustomersAsync(string? search = null)
    {
        await using var db = BulkManagerDb.CreateContext();
        var q = db.Customers.AsNoTracking().Where(x => x.Active);
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(x => x.Name.Contains(search) || x.Phone.Contains(search));
        var list = await q.OrderBy(x => x.Name).ToListAsync();
        var ids = list.Select(x => x.Id).ToList();
        var sales = await db.Sales.AsNoTracking().Where(x => x.CustomerId != null && ids.Contains(x.CustomerId.Value)).ToListAsync();
        return list.Select(x => new CustomerDto(x.Id, x.Name, x.Phone, x.Notes, sales.Where(s => s.CustomerId == x.Id).Sum(s => s.Total - s.AmountPaid))).ToList();
    }

    public async Task<int> SaveCustomerAsync(CustomerDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name)) throw new InvalidOperationException("El nombre es obligatorio.");
        await using var db = BulkManagerDb.CreateContext();
        Customer? entity = dto.Id == 0 ? null : await db.Customers.FindAsync(dto.Id);
        if (entity == null) { entity = new Customer(); db.Customers.Add(entity); }
        entity.Name = dto.Name.Trim(); entity.Phone = dto.Phone.Trim(); entity.Notes = dto.Notes.Trim(); entity.Active = true;
        await db.SaveChangesAsync(); return entity.Id;
    }

    public async Task<List<SupplierDto>> GetSuppliersAsync(string? search = null)
    {
        await using var db = BulkManagerDb.CreateContext();
        var q = db.Suppliers.AsNoTracking().Where(x => x.Active);
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(x => x.Name.Contains(search) || x.Phone.Contains(search) || x.Contact.Contains(search));
        return await q.OrderBy(x => x.Name).Select(x => new SupplierDto(x.Id, x.Name, x.Phone, x.Contact, x.Notes)).ToListAsync();
    }

    public async Task<int> SaveSupplierAsync(SupplierDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name)) throw new InvalidOperationException("El nombre es obligatorio.");
        await using var db = BulkManagerDb.CreateContext();
        Supplier? entity = dto.Id == 0 ? null : await db.Suppliers.FindAsync(dto.Id);
        if (entity == null) { entity = new Supplier(); db.Suppliers.Add(entity); }
        entity.Name = dto.Name.Trim(); entity.Phone = dto.Phone.Trim(); entity.Contact = dto.Contact.Trim(); entity.Notes = dto.Notes.Trim(); entity.Active = true;
        await db.SaveChangesAsync(); return entity.Id;
    }

    public async Task<int> CreateSaleAsync(SaleDto dto)
    {
        if (dto.Lines.Count == 0) throw new InvalidOperationException("La venta no tiene productos.");
        if (dto.AmountPaid < 0 || dto.AmountPaid > dto.Total) throw new InvalidOperationException("El valor pagado no es válido.");
        await using var db = BulkManagerDb.CreateContext();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var productIds = dto.Lines.Select(x => x.ProductId).Distinct().ToList();
            var products = await db.Products.Where(x => productIds.Contains(x.Id) && x.Active).ToDictionaryAsync(x => x.Id);
            decimal total = 0;
            var sale = new Sale { Date = dto.Date, CustomerId = dto.CustomerId, PaymentMethod = dto.PaymentMethod, AmountPaid = dto.AmountPaid, Notes = dto.Notes ?? "" };
            foreach (var line in dto.Lines)
            {
                if (!products.TryGetValue(line.ProductId, out var p)) throw new InvalidOperationException("Hay un producto inválido en la venta.");
                if (line.Quantity <= 0) throw new InvalidOperationException("Las cantidades deben ser mayores que cero.");
                if (p.Stock < line.Quantity) throw new InvalidOperationException($"Stock insuficiente para {p.Name}. Disponible: {p.Stock}.");
                var detail = new SaleDetail { ProductId = p.Id, Quantity = line.Quantity, UnitPrice = line.UnitPrice, UnitCost = p.LastCost };
                sale.Details.Add(detail); total += detail.Subtotal; p.Stock -= line.Quantity;
            }
            sale.Total = total;
            if (Math.Abs(sale.Total - dto.Total) > 0.01m) throw new InvalidOperationException("El total de la venta cambió. Revisa los precios.");
            db.Sales.Add(sale);
            await db.SaveChangesAsync();
            if (sale.AmountPaid > 0)
            {
                db.CashMovements.Add(new CashMovement { Date = sale.Date, Type = CashMovementType.Venta, Concept = "Venta #" + sale.Id, Amount = sale.AmountPaid, IsIncome = true, Reference = sale.Id.ToString() });
                await db.SaveChangesAsync();
            }
            await tx.CommitAsync(); return sale.Id;
        }
        catch { await tx.RollbackAsync(); throw; }
    }

    public async Task<List<SaleDto>> GetSalesAsync(DateTime? from = null, DateTime? to = null)
    {
        await using var db = BulkManagerDb.CreateContext();
        var q = db.Sales.AsNoTracking().Include(x => x.Customer).Include(x => x.Details).ThenInclude(x => x.Product).AsQueryable();
        if (from.HasValue) q = q.Where(x => x.Date >= from.Value);
        if (to.HasValue) q = q.Where(x => x.Date <= to.Value);
        return await q.OrderByDescending(x => x.Date).Select(x => new SaleDto(x.Id, x.Date, x.CustomerId, x.Customer == null ? null : x.Customer.Name, x.PaymentMethod, x.Total, x.AmountPaid, x.Total - x.AmountPaid, x.Notes, x.Details.Select(d => new SaleLineDto(d.ProductId, d.Quantity, d.UnitPrice, d.UnitCost)).ToList())).ToListAsync();
    }

    public async Task<int> CreatePurchaseAsync(PurchaseDto dto)
    {
        if (dto.Lines.Count == 0) throw new InvalidOperationException("La compra no tiene productos.");
        await using var db = BulkManagerDb.CreateContext();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var products = await db.Products.Where(x => dto.Lines.Select(l => l.ProductId).Contains(x.Id)).ToDictionaryAsync(x => x.Id);
            var purchase = new Purchase { Date = dto.Date, SupplierId = dto.SupplierId, PaymentMethod = dto.PaymentMethod, Notes = dto.Notes ?? "" };
            decimal total = 0;
            foreach (var line in dto.Lines)
            {
                if (!products.TryGetValue(line.ProductId, out var p)) throw new InvalidOperationException("Hay un producto inválido en la compra.");
                if (line.Quantity <= 0 || line.UnitCost < 0) throw new InvalidOperationException("Cantidad/costo inválido.");
                purchase.Details.Add(new PurchaseDetail { ProductId = p.Id, Quantity = line.Quantity, UnitCost = line.UnitCost });
                total += line.Quantity * line.UnitCost; p.Stock += line.Quantity; p.LastCost = line.UnitCost;
            }
            purchase.Total = total; db.Purchases.Add(purchase);
            db.CashMovements.Add(new CashMovement { Date = purchase.Date, Type = CashMovementType.Compra, Concept = "Compra a proveedor", Amount = purchase.Total, IsIncome = false });
            await db.SaveChangesAsync();
            await tx.CommitAsync(); return purchase.Id;
        }
        catch { await tx.RollbackAsync(); throw; }
    }

    public async Task<List<PurchaseDto>> GetPurchasesAsync(DateTime? from = null, DateTime? to = null)
    {
        await using var db = BulkManagerDb.CreateContext();
        var q = db.Purchases.AsNoTracking().Include(x => x.Supplier).Include(x => x.Details).AsQueryable();
        if (from.HasValue) q = q.Where(x => x.Date >= from.Value);
        if (to.HasValue) q = q.Where(x => x.Date <= to.Value);
        return await q.OrderByDescending(x => x.Date).Select(x => new PurchaseDto(x.Id, x.Date, x.SupplierId, x.Supplier.Name, x.PaymentMethod, x.Total, x.Notes, x.Details.Select(d => new PurchaseLineDto(d.ProductId, d.Quantity, d.UnitCost)).ToList())).ToListAsync();
    }

    public async Task<int> SaveExpenseAsync(ExpenseDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Concept) || dto.Amount <= 0) throw new InvalidOperationException("Concepto y monto son obligatorios.");
        await using var db = BulkManagerDb.CreateContext();
        var e = new Expense { Date = dto.Date, Concept = dto.Concept.Trim(), Category = dto.Category.Trim(), Amount = dto.Amount, PaymentMethod = dto.PaymentMethod, Notes = dto.Notes.Trim() };
        db.Expenses.Add(e);
        db.CashMovements.Add(new CashMovement { Date = dto.Date, Type = CashMovementType.Gasto, Concept = dto.Concept.Trim(), Amount = dto.Amount, IsIncome = false });
        await db.SaveChangesAsync(); return e.Id;
    }

    public async Task<List<ExpenseDto>> GetExpensesAsync(DateTime? from = null, DateTime? to = null)
    {
        await using var db = BulkManagerDb.CreateContext();
        var q = db.Expenses.AsNoTracking().AsQueryable();
        if (from.HasValue) q = q.Where(x => x.Date >= from.Value);
        if (to.HasValue) q = q.Where(x => x.Date <= to.Value);
        return await q.OrderByDescending(x => x.Date).Select(x => new ExpenseDto(x.Id, x.Date, x.Concept, x.Category, x.Amount, x.PaymentMethod, x.Notes)).ToListAsync();
    }

    public async Task<List<CashMovementDto>> GetCashMovementsAsync(DateTime? from = null, DateTime? to = null)
    {
        await using var db = BulkManagerDb.CreateContext();
        var q = db.CashMovements.AsNoTracking().AsQueryable();
        if (from.HasValue) q = q.Where(x => x.Date >= from.Value);
        if (to.HasValue) q = q.Where(x => x.Date <= to.Value);
        return await q.OrderByDescending(x => x.Date).Select(x => new CashMovementDto(x.Id, x.Date, x.Type, x.Concept, x.Amount, x.IsIncome, x.Reference, x.Notes)).ToListAsync();
    }

    public async Task<int> CreateCashAdjustmentAsync(string concept, decimal amount, bool income, string? notes)
    {
        if (string.IsNullOrWhiteSpace(concept) || amount <= 0) throw new InvalidOperationException("Concepto y monto son obligatorios.");
        await using var db = BulkManagerDb.CreateContext();
        var m = new CashMovement { Date = DateTime.Now, Type = CashMovementType.Ajuste, Concept = concept.Trim(), Amount = amount, IsIncome = income, Notes = notes };
        db.CashMovements.Add(m); await db.SaveChangesAsync(); return m.Id;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        await using var db = BulkManagerDb.CreateContext();
        var today = DateTime.Today; var tomorrow = today.AddDays(1); var month = new DateTime(today.Year, today.Month, 1);
        // SQLite no soporta SUM() directamente sobre columnas decimal.
        // Traemos únicamente los valores necesarios y hacemos la suma en memoria.
        var salesToday = (await db.Sales
            .Where(x => x.Date >= today && x.Date < tomorrow)
            .Select(x => x.Total)
            .ToListAsync()).Sum();

        var purchasesToday = (await db.Purchases
            .Where(x => x.Date >= today && x.Date < tomorrow)
            .Select(x => x.Total)
            .ToListAsync()).Sum();

        var expensesMonth = (await db.Expenses
            .Where(x => x.Date >= month)
            .Select(x => x.Amount)
            .ToListAsync()).Sum();

        var receivables = (await db.Sales
            .Select(x => x.Total - x.AmountPaid)
            .ToListAsync()).Sum();

        var stockValue = (await db.Products
            .Where(x => x.Active)
            .Select(x => x.Stock * x.LastCost)
            .ToListAsync()).Sum();

        var low = await db.Products.CountAsync(x => x.Active && x.Stock <= x.MinimumStock);

        var salesMonth = (await db.Sales
            .Where(x => x.Date >= month)
            .SelectMany(x => x.Details)
            .Select(x => x.Quantity * (x.UnitPrice - x.UnitCost))
            .ToListAsync()).Sum();

        var income = (await db.CashMovements
            .Where(x => x.IsIncome)
            .Select(x => x.Amount)
            .ToListAsync()).Sum();

        var outcome = (await db.CashMovements
            .Where(x => !x.IsIncome)
            .Select(x => x.Amount)
            .ToListAsync()).Sum();
        return new DashboardDto(salesToday, purchasesToday, expensesMonth, salesMonth, receivables, stockValue, low, income - outcome, await db.Products.CountAsync(x => x.Active), await db.Customers.CountAsync(x => x.Active), await db.Suppliers.CountAsync(x => x.Active));
    }
}
