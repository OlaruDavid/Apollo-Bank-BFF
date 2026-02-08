using ApolloBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApolloBank.Persistence;

public class ApolloBankContext(DbContextOptions<ApolloBankContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<PaymentTemplate> PaymentTemplates => Set<PaymentTemplate>();
    public DbSet<LoanRequest> LoanRequests => Set<LoanRequest>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasIndex(u => u.PhoneNumber).IsUnique();
            entity.HasIndex(u => u.EmailAddress).IsUnique();

            entity.Property(u => u.Username).IsRequired();
            entity.Property(u => u.PhoneNumber).IsRequired();
            entity.Property(u => u.EmailAddress).IsRequired();
            entity.Property(u => u.EncryptedPassword).IsRequired();

            entity.Property(u => u.Role)
                 .HasConversion<int>();

            entity.Property(u => u.Balance)
                  .HasPrecision(18, 2);
        });

        modelBuilder.Entity<AccountNumber>(entity =>
        {
            entity.HasKey(an => an.Id);

            entity.HasIndex(an => an.UserId).IsUnique();

            entity.HasOne(an => an.User)
                .WithOne(u => u.AccountNumber)
                .HasForeignKey<AccountNumber>(an => an.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.HasOne(p => p.Sender)
                .WithMany()
                .HasForeignKey(p => p.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.Receiver)
                .WithMany()
                .HasForeignKey(p => p.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(p => p.SenderId);
            entity.HasIndex(p => p.ReceiverId);
            entity.HasIndex(p => p.Timestamp);

            entity.Property(p => p.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            entity.Property(p => p.Description)
                .HasMaxLength(256);

            entity.HasOne<User>(p => p.Sender)
                .WithMany()
                .HasForeignKey(p => p.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<User>(p => p.Receiver)
                .WithMany()
                .HasForeignKey(p => p.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(p => p.ReversedPaymentId);
        });

        modelBuilder.Entity<PaymentTemplate>(entity =>
        {
            entity.HasKey(pt => pt.Id);

            entity.Property(pt => pt.Name).IsRequired().HasMaxLength(100);
            entity.Property(pt => pt.Amount).HasColumnType("decimal(18,2)");

            entity.HasOne(pt => pt.User)
                .WithMany()
                .HasForeignKey(pt => pt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(pt => pt.UserId);
        });

        modelBuilder.Entity<LoanRequest>(entity =>
        {
            entity.HasKey(lr => lr.Id);

            entity.HasOne(lr => lr.User)
                .WithMany()
                .HasForeignKey(lr => lr.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(lr => lr.Amount).HasColumnType("decimal(18,2)");
            entity.HasIndex(lr => lr.UserId);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(n => n.Id);

            entity.HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(n => n.UserId);
            entity.HasIndex(n => n.IsRead);
        });
    }
}
