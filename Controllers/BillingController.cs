using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyApp.Data;
using PharmacyApp.Models;

namespace PharmacyApp.Controllers;

public class BillingController : Controller
{
    private readonly PharmacyDbContext _db;

    public BillingController(PharmacyDbContext db)
    {
        _db = db;
    }

    private bool EnsureLoggedIn()
    {
        return HttpContext.Session.GetInt32("UserId").HasValue;
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (!EnsureLoggedIn()) return RedirectToAction("Login", "Account");
        ViewBag.NextInvoiceNumber = GetNextInvoiceNumber();
        var medicines = _db.Medicines.OrderBy(m => m.MedicineName).Select(m => new { m.MedicineId, m.MedicineName, m.BatchNo, ExpiryDateStr = m.ExpiryDate.ToString("yyyy-MM-dd"), m.Quantity, m.UnitPrice }).ToList();
        ViewBag.MedicinesJson = System.Text.Json.JsonSerializer.Serialize(medicines);
        return View();
    }

    private string GetNextInvoiceNumber()
    {
        var last = _db.SalesMasters.OrderByDescending(s => s.SalesMasterId).FirstOrDefault();
        var nextNum = (last?.SalesMasterId ?? 0) + 1;
        return $"INV-{nextNum:D6}";
    }

    [HttpGet]
    public async Task<IActionResult> GetMedicineBatches(int medicineId, CancellationToken cancellationToken = default)
    {
        var batches = await _db.Medicines
            .Where(m => m.MedicineId == medicineId)
            .Select(m => new { m.MedicineId, m.BatchNo, ExpiryDate = m.ExpiryDate.ToString("yyyy-MM-dd"), m.Quantity, m.UnitPrice })
            .ToListAsync(cancellationToken);
        return Json(batches);
    }

    [HttpPost]
    public async Task<IActionResult> ValidateStock([FromBody] List<StockValidateItem> items, CancellationToken cancellationToken = default)
    {
        var errors = new List<string>();
        foreach (var item in items)
        {
            var med = await _db.Medicines.FindAsync(new object[] { item.MedicineId }, cancellationToken);
            if (med == null)
                errors.Add($"Medicine ID {item.MedicineId} not found.");
            else if (med.Quantity < item.Quantity)
                errors.Add($"{med.MedicineName} (Batch: {med.BatchNo}): requested {item.Quantity}, available {med.Quantity}.");
        }
        return Json(new { valid = errors.Count == 0, errors });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        string InvoiceNumber,
        DateOnly InvoiceDate,
        string CustomerName,
        string? Contact,
        decimal Discount,
        [FromForm] List<int> MedicineId,
        [FromForm] List<string> BatchNo,
        [FromForm] List<string> ExpiryDate,
        [FromForm] List<int> Quantity,
        [FromForm] List<decimal> UnitPrice,
        CancellationToken cancellationToken = default)
    {
        if (!EnsureLoggedIn()) return RedirectToAction("Login", "Account");

        var detailCount = MedicineId?.Count ?? 0;
        if (detailCount == 0)
        {
            TempData["Error"] = "Add at least one medicine to the invoice.";
            return RedirectToAction(nameof(Create));
        }

        var validateItems = new List<StockValidateItem>();
        for (int i = 0; i < detailCount; i++)
        {
            validateItems.Add(new StockValidateItem { MedicineId = MedicineId![i], Quantity = Quantity![i] });
        }
        var existing = await _db.SalesMasters.AnyAsync(s => s.InvoiceNumber == InvoiceNumber, cancellationToken);
        if (existing)
        {
            TempData["Error"] = "Invoice number already exists.";
            return RedirectToAction(nameof(Create));
        }

        decimal subTotal = 0;
        for (int i = 0; i < detailCount; i++)
        {
            var lineTotal = Quantity![i] * UnitPrice![i];
            subTotal += lineTotal;
        }
        var grandTotal = subTotal - Discount;

        using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var master = new SalesMaster
            {
                InvoiceNumber = InvoiceNumber,
                InvoiceDate = InvoiceDate,
                CustomerName = CustomerName,
                Contact = Contact,
                SubTotal = subTotal,
                Discount = Discount,
                GrandTotal = grandTotal
            };
            _db.SalesMasters.Add(master);
            await _db.SaveChangesAsync(cancellationToken);

            for (int i = 0; i < detailCount; i++)
            {
                var med = await _db.Medicines.FindAsync(new object[] { MedicineId![i] }, cancellationToken);
                if (med == null || med.Quantity < Quantity![i])
                {
                    await transaction.RollbackAsync(cancellationToken);
                    TempData["Error"] = $"Insufficient stock for {med?.MedicineName ?? "Medicine"}.";
                    return RedirectToAction(nameof(Create));
                }
                var lineTotal = Quantity[i] * UnitPrice![i];
                _db.SalesDetails.Add(new SalesDetail
                {
                    SalesMasterId = master.SalesMasterId,
                    MedicineId = MedicineId[i],
                    BatchNo = BatchNo![i],
                    ExpiryDate = DateOnly.Parse(ExpiryDate![i]),
                    Quantity = Quantity[i],
                    UnitPrice = UnitPrice[i],
                    LineTotal = lineTotal
                });
                med.Quantity -= Quantity[i];
            }
            await _db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            TempData["Error"] = "An error occurred while saving the invoice.";
            return RedirectToAction(nameof(Create));
        }

        TempData["Success"] = "Invoice saved successfully.";
        return RedirectToAction(nameof(Create));
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        if (!EnsureLoggedIn()) return RedirectToAction("Login", "Account");
        var list = await _db.SalesMasters.OrderByDescending(s => s.SalesMasterId).ToListAsync(cancellationToken);
        return View(list);
    }
}

public class StockValidateItem
{
    public int MedicineId { get; set; }
    public int Quantity { get; set; }
}
