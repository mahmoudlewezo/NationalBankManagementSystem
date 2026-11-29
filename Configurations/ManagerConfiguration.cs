using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalBankManagementSystem.Entities;

namespace NationalBankManagementSystem.Configurations
{
    public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.FullName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(m => m.Email)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(m => m.PhoneNumber)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(m => m.HireDate)
                   .IsRequired();

            builder.Property(m => m.BranchCode)
                   .IsRequired()
                   .HasMaxLength(20);






            // Seed Data
            builder.HasData(
                new Manager
                {
                    Id = 1,
                    FullName = "Ahmed Mohamed",
                    Email = "ahmed@nationalbank.com",
                    PhoneNumber = "01012345678",
                    HireDate = new DateTime(2020, 1, 15),
                    BranchCode = "BR001"
                },

                new Manager
                {
                    Id = 2,
                    FullName = "Mohamed Ali",
                    Email = "mohamed@nationalbank.com",
                    PhoneNumber = "01098765432",
                    HireDate = new DateTime(2021, 5, 10),
                    BranchCode = "BR002"
                }
            );
        }
    }
}