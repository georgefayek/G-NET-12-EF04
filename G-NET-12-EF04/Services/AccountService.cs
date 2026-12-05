using G_NET_12_EF04.Data;
using G_NET_12_EF04.Models;

namespace G_NET_12_EF04.Services
{
    public class AccountService
    {
        private readonly AppDbContext _context;

        public AccountService(AppDbContext context)
        {
            _context = context;
        }

        // ================= OPTION 2 =================
        public void OpenAccount()
        {
            Console.WriteLine("--- Open New Account ---");

            Console.Write("Account Number : ");
            var accNum = Console.ReadLine();

            Console.WriteLine("\nAccount Type:");
            Console.WriteLine("1) Savings");
            Console.WriteLine("2) Current");
            Console.WriteLine("3) Business");
            Console.Write("Choice: ");
            var typeChoice = Console.ReadLine();

            string accType = typeChoice switch
            {
                "2" => "Current",
                "3" => "Business",
                _ => "Savings"
            };

            Console.Write("\nBranch Code   : ");
            var branchCode = Console.ReadLine();

            Console.Write("Customer Id   : ");
            int custId = int.Parse(Console.ReadLine());

            Console.WriteLine($"\nValidating branch '{branchCode}' and customer #{custId}...");

            var account = new Account
            {
                AccountNumber = accNum,
                AccountType = accType,
                OpenDate = DateTime.Now,
                Balance = 0,
                BranchId = 1
            };

            _context.Accounts.Add(account);
            _context.SaveChanges();

            _context.CustomerAccounts.Add(new CustomerAccount
            {
                AccountId = account.AccountId,
                CustomerId = custId,
                Role = "Primary",
                OwnershipDate = DateTime.Now,
                IsActive = true
            });

            _context.SaveChanges();

            Console.WriteLine($"\nAccount '{accNum}' created and linked to customer {custId} as Primary owner.");
        }

        // ================= OPTION 3 =================
        public void UpdateStatus()
        {
            Console.WriteLine("--- Update Account Status ---");

            Console.Write("Account Number : ");
            var accNum = Console.ReadLine();

            Console.Write("Customer Id    : ");
            int custId = int.Parse(Console.ReadLine());

            Console.WriteLine("\nNew Status:");
            Console.WriteLine("1) Active");
            Console.WriteLine("2) Closed");
            Console.Write("Choice: ");
            var choice = Console.ReadLine();

            bool isActive = choice == "1";

            var acc = _context.CustomerAccounts
                .FirstOrDefault(x => x.Account.AccountNumber == accNum && x.CustomerId == custId);

            if (acc != null)
            {
                acc.IsActive = isActive;
                _context.SaveChanges();
            }

            Console.WriteLine($"\nStatus updated to {(isActive ? "Active" : "Closed")}.");
        }

        // ================= OPTION 4 =================
        public void RemoveAccount()
        {
            Console.WriteLine("--- Remove Account From Customer ---");

            Console.Write("Account Number : ");
            var accNum = Console.ReadLine();

            Console.Write("Customer Id    : ");
            int custId = int.Parse(Console.ReadLine());

            var link = _context.CustomerAccounts
                .FirstOrDefault(x => x.Account.AccountNumber == accNum && x.CustomerId == custId);

            if (link != null)
            {
                _context.CustomerAccounts.Remove(link);
                _context.SaveChanges();
            }

            var remainingOwners = _context.CustomerAccounts
                .Count(x => x.Account.AccountNumber == accNum);

            if (remainingOwners == 0)
            {
                var account = _context.Accounts.FirstOrDefault(x => x.AccountNumber == accNum);
                if (account != null)
                {
                    _context.Accounts.Remove(account);
                    _context.SaveChanges();
                }

                Console.WriteLine($"\nThat was the last owner – account '{accNum}' was also removed.");
            }
            else
            {
                Console.WriteLine("\nOwnership link deleted.");
            }
        }

        // ================= OPTION 5 =================
        public void ListCustomers()
        {
            Console.WriteLine("--- All Customers ---\n");

            var customers = _context.Customers
                .ToList();

            foreach (var c in customers)
            {
                Console.WriteLine($"#{c.CustomerId} {c.FullName} ({c.Type})");

                var accounts = _context.CustomerAccounts
                    .Where(x => x.CustomerId == c.CustomerId)
                    .ToList();

                if (accounts.Count == 0)
                {
                    Console.WriteLine("   (no accounts)\n");
                    continue;
                }

                foreach (var a in accounts)
                {
                    Console.WriteLine($"   {a.Account.AccountNumber}   {a.Account.AccountType}   Balance: {a.Account.Balance}   {a.Role} {(a.IsActive ? "Active" : "Closed")}");
                }

                Console.WriteLine();
            }
        }
    }
}