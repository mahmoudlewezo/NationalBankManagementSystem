using Microsoft.EntityFrameworkCore;
using NationalBankManagementSystem.Entities;
using NationalBankManagementSystem.Configurations;

namespace NationalBankManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        // Constructor
        public AppDbContext()
        {
        }

        // DbSets

        public DbSet<Branch> Branches { get; set; }

        public DbSet<Manager> Managers { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Account> Accounts { get; set; }

        public DbSet<CustomerAccount> CustomerAccounts { get; set; }

        public DbSet<BankTransaction> Transactions { get; set; }


        // Database Configuration

    
        protected override void OnConfiguring(
          DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=localhost;" +
                    "Database=NationalBankDB;" +
                    "Trusted_Connection=True;" +
                    "TrustServerCertificate=True;"
                );
            }
        }


        // Fluent API Configurations

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AppDbContext).Assembly
            );
        }
    }
}