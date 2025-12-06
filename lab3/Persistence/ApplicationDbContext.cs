namespace lab3.Persistence;

using Microsoft.EntityFrameworkCore;
using Models;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<Reminder> Reminders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureUser(modelBuilder);
        ConfigureSubscription(modelBuilder);
        ConfigureReminder(modelBuilder);
    }

    private void ConfigureUser(ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<User>();

        e.ToTable("users");

        e.HasKey(u => u.UserId);
        e.Property(u => u.UserId).HasColumnName("user_id");
        e.Property(u => u.Auth0Id).HasColumnName("auth0_id");
        e.Property(u => u.Username).HasColumnName("username");
        e.Property(u => u.Email).HasColumnName("email");
        e.Property(u => u.CreatedAt).HasColumnName("created_at");

        e.HasMany(u => u.Subscriptions)
            .WithOne(s => s.User)
            .HasForeignKey(s => s.UserId);
    }

    private void ConfigureSubscription(ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<Subscription>();

        e.ToTable("subscriptions");

        e.HasKey(s => s.SubscriptionId);
        e.Property(s => s.SubscriptionId).HasColumnName("subscription_id");
        e.Property(s => s.UserId).HasColumnName("user_id");
        e.Property(s => s.ServiceName).HasColumnName("service_name");
        e.Property(s => s.Cost).HasColumnName("cost");
        e.Property(s => s.Currency).HasColumnName("currency");
        e.Property(s => s.BillingCycle).HasColumnName("billing_cycle");
        e.Property(s => s.StartDate).HasColumnName("start_date");
        e.Property(s => s.NextRenewalDate).HasColumnName("next_renewal_date");
        e.Property(s => s.IsActive).HasColumnName("is_active");
        e.Property(s => s.Notes).HasColumnName("notes");

        e.HasMany(s => s.Reminders)
            .WithOne(r => r.Subscription)
            .HasForeignKey(r => r.SubscriptionId);
    }

    private void ConfigureReminder(ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<Reminder>();

        e.ToTable("reminders");

        e.HasKey(r => r.ReminderId);
        e.Property(r => r.ReminderId).HasColumnName("reminder_id");
        e.Property(r => r.SubscriptionId).HasColumnName("subscription_id");
        e.Property(r => r.ReminderDaysBefore).HasColumnName("reminder_days_before");
        e.Property(r => r.IsEnabled).HasColumnName("is_enabled");
        e.Property(r => r.LastSentDate).HasColumnName("last_sent_date");
        e.Property(r => r.CreatedAt).HasColumnName("created_at");
    }
}
