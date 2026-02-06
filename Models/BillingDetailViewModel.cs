namespace PharmacyApp.Models;

public class BillingDetailViewModel
{
    public int? MedicineId { get; set; }
    public string? MedicineName { get; set; }
    public string BatchNo { get; set; } = string.Empty;
    public string ExpiryDate { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
