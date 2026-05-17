using ExpenseTrackingSystemApiNet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTrackingSystemApiNet.Infrastructure.Persistence.Relational.Configurations;

public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ToTable("Expenses");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Description).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Amount).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(e => e.Date).IsRequired();
        builder.HasOne(e => e.Category).WithMany(c => c.Expenses).HasForeignKey(e => e.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.User).WithMany(u => u.Expenses).HasForeignKey(e => e.UserEmail).HasPrincipalKey(u => u.Email).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(e => e.UserEmail);
        builder.HasIndex(e => e.CategoryId);
        builder.HasIndex(e => e.Date);
        builder.HasIndex(e => new { e.UserEmail, e.Date });
    }
}

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();
        builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Description).HasMaxLength(500);
        builder.Property(c => c.UserEmail).IsRequired().HasMaxLength(256);
        builder.HasOne(c => c.User).WithMany(u => u.Categories).HasForeignKey(c => c.UserEmail).HasPrincipalKey(u => u.Email).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(c => new { c.UserEmail, c.Name }).IsUnique();
    }
}

public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
{
    public void Configure(EntityTypeBuilder<Budget> builder)
    {
        builder.ToTable("Budgets");
        builder.HasKey(b => new { b.UserEmail, b.MonthYear });
        builder.Property(b => b.MonthYear).IsRequired().HasMaxLength(50);
        builder.Property(b => b.Amount).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(b => b.Month).IsRequired();
        builder.Property(b => b.Year).IsRequired();
        builder.HasOne(b => b.User).WithMany(u => u.Budgets).HasForeignKey(b => b.UserEmail).HasPrincipalKey(u => u.Email).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(b => b.UserEmail).HasDatabaseName("IX_Budgets_UserEmail");
    }
}

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Email);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(256);
        builder.Property(u => u.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(u => u.LastName).IsRequired().HasMaxLength(100);
        builder.Property(u => u.PasswordHash).IsRequired();
    }
}

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.EntityName).IsRequired().HasMaxLength(100);
        builder.Property(a => a.EntityId).IsRequired().HasMaxLength(50);
        builder.Property(a => a.Action).IsRequired().HasMaxLength(20);
        builder.Property(a => a.ChangedBy).HasMaxLength(100);
        builder.HasIndex(a => new { a.EntityName, a.EntityId });
        builder.HasIndex(a => a.CreatedAt);
    }
}
