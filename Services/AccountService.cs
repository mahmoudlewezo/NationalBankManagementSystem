
using Microsoft.EntityFrameworkCore;
using NationalBankManagementSystem.Data;
using NationalBankManagementSystem.Entities;
using NationalBankManagementSystem.Enums;

namespace NationalBankManagementSystem.Services
{
    public class AccountService
    {
        private readonly AppDbContext _context;

        public AccountService(AppDbContext context)
        {
            _context = context;
        }

        public void OpenAccount()
        {
            try
            {
                Console.WriteLine("\n===== Open New Account =====");

                // 1. Account Number
                string accountNumber = ReadRequired(
                    "Enter Account Number: ", 30);

                bool accountExists = _context.Accounts
                    .Any(a => a.AccountNumber == accountNumber);

                if (accountExists)
                {
                    Console.WriteLine("Error: This account number already exists.");
                    return;
                }

                // 2. Account Type
                Console.WriteLine("\nSelect Account Type:");
                Console.WriteLine("1. Savings");
                Console.WriteLine("2. Current");
                Console.WriteLine("3. Business");

                AccountType accountType;

                while (true)
                {
                    Console.Write("Enter choice: ");
                    string choice = Console.ReadLine() ?? "";

                    if (choice == "1")
                    {
                        accountType = AccountType.Savings;
                        break;
                    }
                    else if (choice == "2")
                    {
                        accountType = AccountType.Current;
                        break;
                    }
                    else if (choice == "3")
                    {
                        accountType = AccountType.Business;
                        break;
                    }

                    Console.WriteLine("Invalid choice. Enter 1, 2, or 3.");
                }

                // 3. Branch Code
                string branchCode = ReadRequired(
                    "Enter Branch Code: ", 20);

                bool branchExists = _context.Branches
                    .Any(b => b.Code == branchCode);

                if (!branchExists)
                {
                    Console.WriteLine("Error: Branch does not exist.");
                    return;
                }

                // 4. Customer ID
                int customerId;

                while (true)
                {
                    Console.Write("Enter Customer ID: ");
                    string input = Console.ReadLine() ?? "";

                    if (int.TryParse(input, out customerId) && customerId > 0)
                        break;

                    Console.WriteLine("Please enter a valid Customer ID.");
                }

                bool customerExists = _context.Customers
                    .Any(c => c.Id == customerId);

                if (!customerExists)
                {
                    Console.WriteLine("Error: Customer does not exist.");
                    return;
                }

                // 5. Ownership Role
                Console.WriteLine("\nSelect Ownership Role:");
                Console.WriteLine("1. Primary");
                Console.WriteLine("2. CoHolder");

                OwnershipRole ownershipRole;

                while (true)
                {
                    Console.Write("Enter choice: ");
                    string choice = Console.ReadLine() ?? "";

                    if (choice == "1")
                    {
                        ownershipRole = OwnershipRole.Primary;
                        break;
                    }
                    else if (choice == "2")
                    {
                        ownershipRole = OwnershipRole.CoHolder;
                        break;
                    }

                    Console.WriteLine("Invalid choice. Enter 1 or 2.");
                }

                // 6. Create Account
                var account = new Account
                {
                    AccountNumber = accountNumber,
                    AccountType = accountType,
                    BranchCode = branchCode,
                    CurrentBalance = 0m,
                    OpeningDate = DateTime.Now,
                    AccountStatus = AccountStatus.Active
                };

                // 7. Link Account to Customer
                var customerAccount = new CustomerAccount
                {
                    CustomerId = customerId,
                    AccountNumber = accountNumber,
                    OwnershipType = ownershipRole,
                    OwnershipStartDate = DateTime.Now
                };

                _context.Accounts.Add(account);
                _context.CustomerAccounts.Add(customerAccount);

                _context.SaveChanges();

                Console.WriteLine("\nAccount opened successfully!");
                Console.WriteLine($"Account Number: {accountNumber}");
                Console.WriteLine($"Customer ID: {customerId}");
                Console.WriteLine($"Branch Code: {branchCode}");
                Console.WriteLine($"Account Type: {accountType}");
                Console.WriteLine($"Ownership Role: {ownershipRole}");
            }
            catch (DbUpdateException)
            {
                Console.WriteLine(
                    "Database error: Could not open the account. Check the entered data.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }

        private string ReadRequired(string message, int maxLength)
        {
            while (true)
            {
                Console.Write(message);
                string value = (Console.ReadLine() ?? "").Trim();

                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("This field is required.");
                    continue;
                }

                if (value.Length > maxLength)
                {
                    Console.WriteLine(
                        $"Maximum allowed length is {maxLength} characters.");
                    continue;
                }

                return value;
            }
        }

        public void ToggleAccountStatus()
        {
            try
            {
                Console.WriteLine("\n===== Update Account Status =====");

                // 1. Read Account Number
                string accountNumber = ReadRequired(
                    "Enter Account Number: ", 30);

                // 2. Read Customer ID
                int customerId;

                while (true)
                {
                    Console.Write("Enter Customer ID: ");
                    string input = Console.ReadLine() ?? "";

                    if (int.TryParse(input, out customerId) && customerId > 0)
                        break;

                    Console.WriteLine("Please enter a valid Customer ID.");
                }

                // 3. Find the CustomerAccount and load its Account
                var customerAccount = _context.CustomerAccounts
                    .Include(ca => ca.Account)
                    .FirstOrDefault(ca =>
                        ca.AccountNumber == accountNumber &&
                        ca.CustomerId == customerId);

                if (customerAccount == null)
                {
                    Console.WriteLine(
                        "Error: This account is not associated with this customer.");
                    return;
                }

                // 4. Toggle Account Status
                var account = customerAccount.Account;

                if (account.AccountStatus == AccountStatus.Active)
                {
                    account.AccountStatus = AccountStatus.Closed;
                }
                else
                {
                    account.AccountStatus = AccountStatus.Active;
                }

                // 5. Save Changes
                _context.SaveChanges();

                Console.WriteLine("\nAccount status updated successfully!");
                Console.WriteLine($"Account Number: {account.AccountNumber}");
                Console.WriteLine($"New Status: {account.AccountStatus}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }



        public void RemoveAccountFromCustomer()
        {
            try
            {
                Console.WriteLine("\n===== Remove Account from Customer =====");

                // 1. Read Account Number
                string accountNumber = ReadRequired(
                    "Enter Account Number: ", 30);

                // 2. Read Customer ID
                int customerId;

                while (true)
                {
                    Console.Write("Enter Customer ID: ");
                    string input = Console.ReadLine() ?? "";

                    if (int.TryParse(input, out customerId) && customerId > 0)
                        break;

                    Console.WriteLine("Please enter a valid Customer ID.");
                }

                // 3. Find the relationship
                var customerAccount = _context.CustomerAccounts
                    .FirstOrDefault(ca =>
                        ca.AccountNumber == accountNumber &&
                        ca.CustomerId == customerId);

                if (customerAccount == null)
                {
                    Console.WriteLine(
                        "Error: This account is not associated with this customer.");
                    return;
                }

                // 4. Remove only the relationship
                _context.CustomerAccounts.Remove(customerAccount);

                // 5. Save Changes
                _context.SaveChanges();

                Console.WriteLine("\nAccount removed from customer successfully!");
                Console.WriteLine($"Account Number: {accountNumber}");
                Console.WriteLine($"Customer ID: {customerId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }


    }
}

