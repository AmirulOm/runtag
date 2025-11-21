using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Runtag.Data.Entities;
using Runtag.Data.Entities.Audit;
using Runtag.Data.Entities.Bibs;
using Runtag.Data.Entities.Events;
using Runtag.Data.Entities.Faces;
using Runtag.Data.Entities.Orders;
using Runtag.Data.Entities.Payouts;
using Runtag.Data.Entities.Photos;

namespace Runtag.Data;

public class RuntagDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid,
    IdentityUserClaim<Guid>, IdentityUserRole<Guid>, IdentityUserLogin<Guid>,
    IdentityRoleClaim<Guid>, IdentityUserToken<Guid>>
{
    public RuntagDbContext(DbContextOptions<RuntagDbContext> options) : base(options)
    {
    }

    public DbSet<Event> Events => Set<Event>();
    public DbSet<EventPage> EventPages => Set<EventPage>();
    public DbSet<Photo> Photos => Set<Photo>();
    public DbSet<Bib> Bibs => Set<Bib>();
    public DbSet<PhotoBib> PhotoBibs => Set<PhotoBib>();
    public DbSet<FaceEmbedding> FaceEmbeddings => Set<FaceEmbedding>();
    public DbSet<ParticipantFace> ParticipantFaces => Set<ParticipantFace>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Withdrawal> Withdrawals => Set<Withdrawal>();
    public DbSet<PhotographerEarning> PhotographerEarnings => Set<PhotographerEarning>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Identity table names
        builder.Entity<ApplicationUser>(b =>
        {
            b.ToTable("users");
            b.Property(u => u.Id).HasColumnName("id");
        });

        builder.Entity<ApplicationRole>(b =>
        {
            b.ToTable("roles");
            b.Property(r => r.Id).HasColumnName("id");
        });

        builder.Entity<IdentityUserRole<Guid>>().ToTable("user_roles");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("user_claims");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("user_logins");
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("role_claims");
        builder.Entity<IdentityUserToken<Guid>>().ToTable("user_tokens");

        // Events
        builder.Entity<Event>(b =>
        {
            b.ToTable("events");
            b.Property(e => e.Id).HasColumnName("id");
        });

        builder.Entity<EventPage>(b =>
        {
            b.ToTable("event_pages");
            b.Property(e => e.Id).HasColumnName("id");
        });

        builder.Entity<Photo>(b =>
        {
            b.ToTable("photos");
            b.Property(p => p.Id).HasColumnName("id");
        });

        builder.Entity<Bib>(b =>
        {
            b.ToTable("bibs");
            b.Property(x => x.Id).HasColumnName("id");
        });

        builder.Entity<PhotoBib>(b =>
        {
            b.ToTable("photo_bibs");
            b.Property(x => x.Id).HasColumnName("id");
        });

        builder.Entity<FaceEmbedding>(b =>
        {
            b.ToTable("face_embeddings");
            b.Property(x => x.Id).HasColumnName("id");
        });

        builder.Entity<ParticipantFace>(b =>
        {
            b.ToTable("participant_faces");
            b.Property(x => x.Id).HasColumnName("id");
        });

        builder.Entity<Order>(b =>
        {
            b.ToTable("orders");
            b.Property(x => x.Id).HasColumnName("id");
            // one-to-one Order-Payment with Payment as dependent using orders.payment_id FK
            b.HasOne(o => o.Payment)
             .WithOne(p => p.Order)
             .HasForeignKey<Payment>(p => p.OrderId);
        });

        builder.Entity<OrderItem>(b =>
        {
            b.ToTable("order_items");
            b.Property(x => x.Id).HasColumnName("id");
        });

        builder.Entity<Payment>(b =>
        {
            b.ToTable("payments");
            b.Property(x => x.Id).HasColumnName("id");
        });

        builder.Entity<Withdrawal>(b =>
        {
            b.ToTable("withdrawals");
            b.Property(x => x.Id).HasColumnName("id");
        });

        builder.Entity<PhotographerEarning>(b =>
        {
            b.ToTable("photographer_earnings");
            b.Property(x => x.Id).HasColumnName("id");
        });

        builder.Entity<AuditLog>(b =>
        {
            b.ToTable("audit_logs");
            b.Property(x => x.Id).HasColumnName("id");
        });
    }
}
