using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyApp.Data;
using PharmacyApp.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PharmacyApp.Controllers;

public class InventoryController : Controller
{
    private readonly PharmacyDbContext _db;

    public InventoryController(PharmacyDbContext db)
    {
        _db = db;
    }

    private bool EnsureLoggedIn()
    {
        if (!HttpContext.Session.GetInt32("UserId").HasValue)
        {
            return false;
        }
        return true;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        if (!EnsureLoggedIn()) return RedirectToAction("Login", "Account");
        var list = await _db.Medicines.OrderBy(m => m.MedicineName).ToListAsync(cancellationToken);
        return View(list);
    }

    public async Task<IActionResult> View(int id, CancellationToken cancellationToken = default)
    {
        if (!EnsureLoggedIn()) return RedirectToAction("Login", "Account");
        var item = await _db.Medicines.FindAsync(new object[] { id }, cancellationToken);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        if (!EnsureLoggedIn()) return RedirectToAction("Login", "Account");
        var item = await _db.Medicines.FindAsync(new object[] { id }, cancellationToken);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int MedicineId, string MedicineName, string BatchNo, DateOnly ExpiryDate, int Quantity, decimal UnitPrice, CancellationToken cancellationToken = default)
    {
        if (!EnsureLoggedIn()) return RedirectToAction("Login", "Account");
        var item = await _db.Medicines.FindAsync(new object[] { MedicineId }, cancellationToken);
        if (item == null) return NotFound();
        item.MedicineName = MedicineName;
        item.BatchNo = BatchNo;
        item.ExpiryDate = ExpiryDate;
        item.Quantity = Quantity;
        item.UnitPrice = UnitPrice;
        await _db.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        if (!EnsureLoggedIn()) return RedirectToAction("Login", "Account");
        var item = await _db.Medicines.FindAsync(new object[] { id }, cancellationToken);
        if (item != null)
        {
            _db.Medicines.Remove(item);
            await _db.SaveChangesAsync(cancellationToken);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (!EnsureLoggedIn()) return RedirectToAction("Login", "Account");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string MedicineName, string BatchNo, DateOnly ExpiryDate, int Quantity, decimal UnitPrice, CancellationToken cancellationToken = default)
    {
        if (!EnsureLoggedIn()) return RedirectToAction("Login", "Account");
        var existing = await _db.Medicines.FirstOrDefaultAsync(m => m.MedicineName == MedicineName && m.BatchNo == BatchNo, cancellationToken);
        if (existing != null)
        {
            ModelState.AddModelError("", "A medicine with this name and batch already exists.");
            return View();
        }
        _db.Medicines.Add(new Medicine
        {
            MedicineName = MedicineName,
            BatchNo = BatchNo,
            ExpiryDate = ExpiryDate,
            Quantity = Quantity,
            UnitPrice = UnitPrice
        });
        await _db.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ExportExcel(CancellationToken cancellationToken = default)
    {
        if (!EnsureLoggedIn()) return RedirectToAction("Login", "Account");
        var list = await _db.Medicines.OrderBy(m => m.MedicineName).ToListAsync(cancellationToken);
        using var workbook = new ClosedXML.Excel.XLWorkbook();
        var sheet = workbook.Worksheets.Add("Stock");
        sheet.Cell(1, 1).Value = "Medicine Name";
        sheet.Cell(1, 2).Value = "Batch No";
        sheet.Cell(1, 3).Value = "Expiry Date";
        sheet.Cell(1, 4).Value = "Quantity";
        sheet.Cell(1, 5).Value = "Unit Price";
        int row = 2;
        foreach (var m in list)
        {
            sheet.Cell(row, 1).Value = m.MedicineName;
            sheet.Cell(row, 2).Value = m.BatchNo;
            sheet.Cell(row, 3).Value = m.ExpiryDate.ToString("yyyy-MM-dd");
            sheet.Cell(row, 4).Value = m.Quantity;
            sheet.Cell(row, 5).Value = (double)m.UnitPrice;
            row++;
        }
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Position = 0;
        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PharmacyStock.xlsx");
    }

    public async Task<IActionResult> ExportPdf(CancellationToken cancellationToken = default)
    {
        if (!EnsureLoggedIn()) return RedirectToAction("Login", "Account");
        var list = await _db.Medicines.OrderBy(m => m.MedicineName).ToListAsync(cancellationToken);
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.Header().Text("Pharmacy Stock List").Bold().FontSize(18);
                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(3f);
                        c.RelativeColumn(1.5f);
                        c.RelativeColumn(1.5f);
                        c.RelativeColumn(1f);
                        c.RelativeColumn(1f);
                    });
                    table.Header(h =>
                    {
                        h.Cell().Element(CellStyle).Text("Medicine Name");
                        h.Cell().Element(CellStyle).Text("Batch No");
                        h.Cell().Element(CellStyle).Text("Expiry Date");
                        h.Cell().Element(CellStyle).Text("Quantity");
                        h.Cell().Element(CellStyle).Text("Unit Price");
                    });
                    foreach (var m in list)
                    {
                        table.Cell().Element(CellStyle).Text(m.MedicineName);
                        table.Cell().Element(CellStyle).Text(m.BatchNo);
                        table.Cell().Element(CellStyle).Text(m.ExpiryDate.ToString("yyyy-MM-dd"));
                        table.Cell().Element(CellStyle).Text(m.Quantity.ToString());
                        table.Cell().Element(CellStyle).Text(m.UnitPrice.ToString("N2"));
                    }
                });
            });
        });
        var pdfBytes = document.GeneratePdf();
        return File(pdfBytes, "application/pdf", "PharmacyStock.pdf");
    }

    private static IContainer CellStyle(IContainer c)
    {
        return c.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).PaddingVertical(4).PaddingHorizontal(4);
    }
}
