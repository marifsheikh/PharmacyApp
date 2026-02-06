namespace PharmacyApp.Models;

public class SalesMaster
{
    public int SalesMasterId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateOnly InvoiceDate { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string? Contact { get; set; }
    public decimal SubTotal { get; set; }
    public decimal Discount { get; set; }
    public decimal GrandTotal { get; set; }
    public DateTime? CreatedAt { get; set; }

    public ICollection<SalesDetail> SalesDetails { get; set; } = new List<SalesDetail>();
}
