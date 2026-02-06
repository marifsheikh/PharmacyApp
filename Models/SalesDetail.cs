namespace PharmacyApp.Models;

public class SalesDetail
{
    public int SalesDetailId { get; set; }
    public int SalesMasterId { get; set; }
    public int MedicineId { get; set; }
    public string BatchNo { get; set; } = string.Empty;
    public DateOnly ExpiryDate { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }

    public SalesMaster? SalesMaster { get; set; }
    public Medicine? Medicine { get; set; }
}
