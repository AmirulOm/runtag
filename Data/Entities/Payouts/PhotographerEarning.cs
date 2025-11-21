using Runtag.Data.Entities.Orders;

namespace Runtag.Data.Entities.Payouts;

public class PhotographerEarning
{
    public Guid Id { get; set; }
    public Guid OrderItemId { get; set; }
    public Guid PhotographerId { get; set; }
    public int AmountCents { get; set; }
    public string Currency { get; set; } = "MYR";
    public DateTime CreatedAt { get; set; }
    public Guid? WithdrawalId { get; set; }

    public OrderItem OrderItem { get; set; } = default!;
    public ApplicationUser Photographer { get; set; } = default!;
    public Withdrawal? Withdrawal { get; set; }
}
