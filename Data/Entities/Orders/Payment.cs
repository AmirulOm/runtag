namespace Runtag.Data.Entities.Orders;

public class Payment
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public string ExternalPaymentId { get; set; } = default!;
    public string Provider { get; set; } = "BillPlz";
    public int AmountCents { get; set; }
    public string Currency { get; set; } = "MYR";
    public string Status { get; set; } = "pending";
    public string? GatewayResponse { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Order Order { get; set; } = default!;
}
