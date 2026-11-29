using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBankManagementSystem.Entities;

namespace NationalBankManagementSystem.Configurations
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            // Primary Key
            builder.HasKey(b => b.Code);

            // Properties
            builder.Property(b => b.Code)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(b => b.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(b => b.Address)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(b => b.PhoneNumber)
                   .IsRequired()
                   .HasMaxLength(20);

            // One-to-One: Branch - Manager
            builder.HasOne(b => b.Manager)
                   .WithOne(m => m.Branch)
                   .HasForeignKey<Manager>(m => m.BranchCode);

            // Seed Data
            builder.HasData(
                new Branch
                {
                    Code = "BR001",
                    Name = "Cairo Main Branch",
                    Address = "Nasr City, Cairo",
                    PhoneNumber = "0223456789"
                },

                new Branch
                {
                    Code = "BR002",
                    Name = "Alexandria Branch",
                    Address = "Smouha, Alexandria",
                    PhoneNumber = "0345678910"
                }
            );
        }
    }
}