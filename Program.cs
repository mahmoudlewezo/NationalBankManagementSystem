using NationalBankManagementSystem.Data;
using NationalBankManagementSystem.Services;

namespace NationalBankManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();

            var customerService = new CustomerService(context);
            var accountService = new AccountService(context);

            bool exit = false;

            while (!exit)
            {
                Console.Clear();

                Console.WriteLine("====================================");
                Console.WriteLine("     NATIONAL BANK MANAGEMENT");
                Console.WriteLine("====================================");

                Console.WriteLine("1. Add New Customer");
                Console.WriteLine("2. Open New Account");
                Console.WriteLine("3. Update Account Status");
                Console.WriteLine("4. Remove Account From Customer");
                Console.WriteLine("5. List All Customers");
                Console.WriteLine("0. Exit");

                Console.WriteLine("====================================");

                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        customerService.AddCustomer();
                        break;

                    case "2":
                        accountService.OpenAccount();
                        break;

                    case "3":
                        accountService.ToggleAccountStatus();
                        break;

                    case "4":
                        accountService.RemoveAccountFromCustomer();
                        break;

                    case "5":
                        customerService.ListCustomersWithAccounts();
                        break;

                    case "0":
                        exit = true;
                        Console.WriteLine("Thank you for using National Bank System!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice! Please try again.");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        "Press any key to return to the menu..."
                    );

                    Console.ReadKey();
                }
            }
        }
    }
}