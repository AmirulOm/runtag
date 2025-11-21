namespace Runtag.Data.Entities.Payouts;

public class Withdrawal
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int AmountCents { get; set; }
    public string Currency { get; set; } = "MYR";
    public string Status { get; set; } = "requested";
    public string? Method { get; set; }
    public string? PayoutReference { get; set; }
    public DateTime RequestedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public string? Notes { get; set; }

    public ApplicationUser User { get; set; } = default!;
}
