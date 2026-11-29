using Microsoft.EntityFrameworkCore;
using NationalBankManagementSystem.Data;
using NationalBankManagementSystem.Entities;
using NationalBankManagementSystem.Enums;
using System.Net.Mail;
using System.Linq;

namespace NationalBankManagementSystem.Services
{
    public class CustomerService
    {
        private readonly AppDbContext _context;

        public CustomerService(AppDbContext context)
        {
            _context = context;
        }
        public void AddCustomer()
        {
            Console.Clear();

            Console.WriteLine("====================================");
            Console.WriteLine("          ADD NEW CUSTOMER");
            Console.WriteLine("====================================");

            // 1. Full Name
            string fullName = ReadRequired(
                "Enter Full Name: ", 150);

            // 2. National ID
            string nationalId = ReadRequired(
                "Enter National ID: ", 20);

            // Check duplicate National ID
            bool exists = _context.Customers
                .Any(c => c.NationalId == nationalId);

            if (exists)
            {
                Console.WriteLine("This National ID already exists!");
                return;
            }

            // 3. Date Of Birth
            DateTime dateOfBirth;

            while (true)
            {
                Console.Write("Enter Date Of Birth (dd/MM/yyyy): ");

                string input = Console.ReadLine() ?? "";

                if (DateTime.TryParseExact(
                    input,
                    "dd/MM/yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out dateOfBirth)
                    && dateOfBirth.Date < DateTime.Today)
                {
                    break;
                }

                Console.WriteLine("Invalid date! Please try again.");
            }

            // 4. Email
            string email;

            while (true)
            {
                email = ReadRequired("Enter Email: ", 150);

                try
                {
                    var mailAddress = new MailAddress(email);

                    if (mailAddress.Address == email)
                        break;
                }
                catch (FormatException)
                {
                }

                Console.WriteLine("Invalid Email! Please enter a valid email.");
            }

            // 5. Phone
            string phoneNumber = ReadRequired(
                "Enter Phone Number: ", 20);

            // 6. Address
            string address = ReadRequired(
                "Enter Address: ", 200);

            // 7. Customer Type
            CustomerType customerType;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Select Customer Type:");
                Console.WriteLine("1. Individual");
                Console.WriteLine("2. Business");

                Console.Write("Your choice: ");

                string typeChoice = Console.ReadLine() ?? "";

                if (typeChoice == "1")
                {
                    customerType = CustomerType.Individual;
                    break;
                }
                else if (typeChoice == "2")
                {
                    customerType = CustomerType.Business;
                    break;
                }

                Console.WriteLine("Invalid choice! Try again.");
            }

            // Create Customer Object
            var customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dateOfBirth,
                Email = email,
                PhoneNumber = phoneNumber,
                Address = address,
                CustomerType = customerType
            };

            // Save To Database
            try
            {
                _context.Customers.Add(customer);

                _context.SaveChanges();

                Console.WriteLine();
                Console.WriteLine("Customer Added Successfully!");
                Console.WriteLine($"Customer ID: {customer.Id}");
                Console.WriteLine($"Name: {customer.FullName}");
                Console.WriteLine($"Type: {customer.CustomerType}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while adding customer:");
                Console.WriteLine(ex.Message);
            }
        }
        private string ReadRequired(string message, int maxLength)
        {
            while (true)
            {
                Console.Write(message);

                string value = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("This field is required!");
                    continue;
                }

                if (value.Length > maxLength)
                {
                    Console.WriteLine(
                        $"Maximum allowed length is {maxLength} characters!"
                    );

                    continue;
                }

                return value;
            }
        }

        public void ListCustomersWithAccounts()
        {
            try
            {
                Console.WriteLine("\n===== Customers and Their Accounts =====");

                // Eager Loading
                var customers = _context.Customers
                    .Include(c => c.CustomerAccounts)
                        .ThenInclude(ca => ca.Account)
                    .ToList();

                if (!customers.Any())
                {
                    Console.WriteLine("No customers found.");
                    return;
                }

                foreach (var customer in customers)
                {
                    Console.WriteLine("\n----------------------------------");
                    Console.WriteLine($"Customer ID: {customer.Id}");
                    Console.WriteLine($"Full Name: {customer.FullName}");
                    Console.WriteLine($"National ID: {customer.NationalId}");
                    Console.WriteLine($"Email: {customer.Email}");
                    Console.WriteLine($"Phone: {customer.PhoneNumber}");
                    Console.WriteLine($"Address: {customer.Address}");
                    Console.WriteLine($"Customer Type: {customer.CustomerType}");

                    Console.WriteLine("\nCustomer Accounts:");

                    if (!customer.CustomerAccounts.Any())
                    {
                        Console.WriteLine("No accounts associated with this customer.");
                        continue;
                    }

                    foreach (var customerAccount in customer.CustomerAccounts)
                    {
                        var account = customerAccount.Account;

                        Console.WriteLine("\n  Account Number: " + account.AccountNumber);
                        Console.WriteLine("  Account Type: " + account.AccountType);
                        Console.WriteLine("  Current Balance: " + account.CurrentBalance);
                        Console.WriteLine("  Account Status: " + account.AccountStatus);
                        Console.WriteLine("  Branch Code: " + account.BranchCode);
                        Console.WriteLine("  Ownership Role: " + customerAccount.OwnershipType);
                        Console.WriteLine("  Ownership Start Date: " + customerAccount.OwnershipStartDate);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

    }
}
