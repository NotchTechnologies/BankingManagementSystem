using BankingManagement.Domain.Entities;
using BankingManagement.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankingManagement.Infrastructure.Persistence.Configurations;

public sealed class CustomerConfiguration
    : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers");

        builder.HasKey(customer => customer.Id);

        // Internal Customer ID (GUID)
        builder.Property(customer => customer.Id)
            .HasConversion(
                id => id.Value,
                value => CustomerId.From(value))
            .HasColumnName("id")
            .ValueGeneratedNever();

        // Business Customer Number
        builder.Property(customer => customer.CustomerNumber)
            .HasConversion(
                number => number.Value,
                value => CustomerNumber.From(value))
            .HasColumnName("customer_number")
            .HasMaxLength(12)
            .IsRequired();

        builder.HasIndex(customer => customer.CustomerNumber)
            .IsUnique();

        // Customer name
        builder.Property(customer => customer.FirstName)
            .HasColumnName("first_name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(customer => customer.LastName)
            .HasColumnName("last_name")
            .HasMaxLength(100)
            .IsRequired();

        // Email value object
        builder.Property(customer => customer.Email)
            .HasConversion(
                email => email.Value,
                value => EmailAddress.From(value))
            .HasColumnName("email")
            .HasMaxLength(254)
            .IsRequired();

        // Phone number value object
        builder.Property(customer => customer.PhoneNumber)
            .HasConversion(
                phone => phone.Value,
                value => PhoneNumber.From(value))
            .HasColumnName("phone_number")
            .HasMaxLength(16)
            .IsRequired();

        // Customer status
        builder.Property(customer => customer.Status)
            .HasColumnName("status")
            .HasConversion<int>()
            .IsRequired();

        // Audit timestamps
        builder.Property(customer => customer.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(customer => customer.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamp with time zone");
    }
}