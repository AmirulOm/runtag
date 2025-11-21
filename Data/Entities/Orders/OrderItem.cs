using Runtag.Data.Entities.Photos;

namespace Runtag.Data.Entities.Orders;

public class OrderItem
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid PhotoId { get; set; }
    public int PriceCents { get; set; }
    public string Currency { get; set; } = "MYR";
    public string LicenseType { get; set; } = "personal";
    public string ResolutionType { get; set; } = "original";
    public int Quantity { get; set; } = 1;

    public Order Order { get; set; } = default!;
    public Photo Photo { get; set; } = default!;
}
