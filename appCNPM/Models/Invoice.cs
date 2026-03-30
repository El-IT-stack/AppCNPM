namespace GymManagementMvc.Models;

public class Invoice
{
    public int Id { get; set; }
    public string InvoiceCode { get; set; } = string.Empty;
    public string MemberName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
