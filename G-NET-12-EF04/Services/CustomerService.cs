using G_NET_12_EF04.Data;
using G_NET_12_EF04.Models;

namespace G_NET_12_EF04.Services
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
            Console.WriteLine("--- Add New Customer ---");

            Console.Write("Full Name      : ");
            var name = Console.ReadLine();

            Console.Write("National ID    : ");
            var nid = Console.ReadLine();

            Console.Write("Date of Birth  : (yyyy-mm-dd) ");
            var dob = DateTime.Parse(Console.ReadLine());

            Console.Write("Email          : ");
            var email = Console.ReadLine();

            Console.Write("Phone          : ");
            var phone = Console.ReadLine();

            Console.Write("Address        : ");
            var address = Console.ReadLine();

            Console.WriteLine("\nCustomer Type:");
            Console.WriteLine("1) Individual");
            Console.WriteLine("2) Business");
            Console.Write("Choice: ");
            var typeChoice = Console.ReadLine();

            var type = typeChoice == "2" ? "Business" : "Individual";

            var customer = new Customer
            {
                FullName = name,
                NationalId = nid,
                DOB = dob,
                Email = email,
                Phone = phone,
                Address = address,
                Type = type
            };

            _context.Customers.Add(customer);
            _context.SaveChanges();

            Console.WriteLine($"\nCustomer created successfully. CustomerId = {customer.CustomerId}");
        }
    }
}