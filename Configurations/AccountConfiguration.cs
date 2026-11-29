using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBankManagementSystem.Entities;

namespace NationalBankManagementSystem.Configurations
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.HasKey(a => a.AccountNumber);

            builder.Property(a => a.AccountNumber)
                   .IsRequired()
                   .HasMaxLength(30);

            builder.Property(a => a.CurrentBalance)
                   .HasPrecision(18, 2)
                   .IsRequired();

            builder.Property(a => a.AccountType)
                   .IsRequired();

            builder.Property(a => a.OpeningDate)
                   .IsRequired();

            builder.Property(a => a.AccountStatus)
                   .IsRequired();

            builder.Property(a => a.BranchCode)
                   .IsRequired()
                   .HasMaxLength(20);

            // Many-to-One: Account - Branch
            builder.HasOne(a => a.Branch)
                   .WithMany(b => b.Accounts)
                   .HasForeignKey(a => a.BranchCode);

            // One-to-Many: Account - CustomerAccount
            builder.HasMany(a => a.CustomerAccounts)
                   .WithOne(ca => ca.Account)
                   .HasForeignKey(ca => ca.AccountNumber);

            // One-to-Many: Account - Transaction
            builder.HasMany(a => a.Transactions)
                   .WithOne(t => t.Account)
                   .HasForeignKey(t => t.AccountNumber);
        }
    }
}
