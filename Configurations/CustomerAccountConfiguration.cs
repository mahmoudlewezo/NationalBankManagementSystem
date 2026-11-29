using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBankManagementSystem.Entities;

namespace NationalBankManagementSystem.Configurations
{
    public class CustomerAccountConfiguration
        : IEntityTypeConfiguration<CustomerAccount>
    {
        public void Configure(EntityTypeBuilder<CustomerAccount> builder)
        {
            // Composite Primary Key
            builder.HasKey(ca => new
            {
                ca.CustomerId,
                ca.AccountNumber
            });

            builder.Property(ca => ca.AccountNumber)
                   .IsRequired()
                   .HasMaxLength(30);

            builder.Property(ca => ca.OwnershipType)
                   .IsRequired();

            builder.Property(ca => ca.OwnershipStartDate)
                   .IsRequired();

            // Many-to-One: CustomerAccount - Customer
            builder.HasOne(ca => ca.Customer)
                   .WithMany(c => c.CustomerAccounts)
                   .HasForeignKey(ca => ca.CustomerId);

            // Many-to-One: CustomerAccount - Account
            builder.HasOne(ca => ca.Account)
                   .WithMany(a => a.CustomerAccounts)
                   .HasForeignKey(ca => ca.AccountNumber);
        }
    }
}
