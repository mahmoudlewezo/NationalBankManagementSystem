using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBankManagementSystem.Entities;

namespace NationalBankManagementSystem.Configurations
{
    public class BankTransactionConfiguration
        : IEntityTypeConfiguration<BankTransaction>
    {
        public void Configure(EntityTypeBuilder<BankTransaction> builder)
        {
            builder.HasKey(t => t.TransactionNumber);

            builder.Property(t => t.TransactionDate)
                   .IsRequired();

            builder.Property(t => t.Amount)
                   .HasPrecision(18, 2)
                   .IsRequired();

            builder.Property(t => t.TransactionType)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(t => t.Note)
                   .HasMaxLength(500);

            builder.Property(t => t.AccountNumber)
                   .IsRequired()
                   .HasMaxLength(30);

            // One-to-Many: Account - Transaction
            builder.HasOne(t => t.Account)
                   .WithMany(a => a.Transactions)
                   .HasForeignKey(t => t.AccountNumber);
        }
    }
}
