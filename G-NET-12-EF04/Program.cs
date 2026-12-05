using G_NET_12_EF04.Data;
using G_NET_12_EF04.Services;

class Program
{
    static void Main()
    {
        #region The National Bank
        using var context = new AppDbContext();

        var customerService = new CustomerService(context);
        var accountService = new AccountService(context);

        while (true)
        {
            Console.Clear();

            Console.WriteLine("========================================");
            Console.WriteLine("      National Bank – Management");
            Console.WriteLine("========================================");
            Console.WriteLine("1) Add a new Customer");
            Console.WriteLine("2) Open a new Account for a Customer");
            Console.WriteLine("3) Update Account Status (Active / Closed)");
            Console.WriteLine("4) Remove an Account from a Customer");
            Console.WriteLine("5) List all Customers (with accounts)");
            Console.WriteLine("0) Exit");
            Console.WriteLine("----------------------------------------");
            Console.Write("Enter choice: ");

            var choice = Console.ReadLine();

            Console.Clear();

            switch (choice)
            {
                case "1": customerService.AddCustomer(); break;
                case "2": accountService.OpenAccount(); break;
                case "3": accountService.UpdateStatus(); break;
                case "4": accountService.RemoveAccount(); break;
                case "5": accountService.ListCustomers(); break;
                case "0": return;
                default: Console.WriteLine("Invalid choice"); break;
            }

            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ReadKey();
        }
        #endregion
    }
}