using System;
using CoolShop.Domain;
using CoolShop.Application;
using CoolShop.Data;

namespace CoolShop.Demo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- CoolShop DDD Demo ---");

            // 1. SETUP (Infrastructure)
            // In a real app, this connection string would come from config.
            // We use the Repository interface so we can swap AdoNet with EF later.
            var repo = new AdoNetCustomerRepository("Data Source=(localdb)\\mssqllocaldb;Initial Catalog=DesignPatternDB;Integrated Security=True;TrustServerCertificate=True"); 
            var service = new CustomerService(repo);

            // 2. DOMAIN LOGIC (Thinking in DDD)
            // Let's create a Lead first.
            Console.WriteLine("\nScenario 1: Adding a Lead");
            var lead = new Customer(new LeadValidationStrategy())
            {
                CustomerName = "John Doe",
                PhoneNumber = "1234567890",
                Type = CustomerType.Lead
            };

            try
            {
                service.SaveCustomer(lead);
                Console.WriteLine("Lead saved successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            // 3. MEMENTO PATTERN (The 'Cancel' requirement)
            Console.WriteLine("\nScenario 2: Editing a Customer and Canceling");
            var customer = new Customer(new CustomerValidationStrategy())
            {
                CustomerName = "Jane Smith",
                PhoneNumber = "9876543210",
                BillAmount = 500,
                BillDate = DateTime.Now,
                CustomerAddress = "Mumbai",
                Type = CustomerType.Customer
            };

            // Before editing, we 'SaveState'
            customer.SaveState();
            Console.WriteLine($"Original Address: {customer.CustomerAddress}");

            // User changes address on UI
            customer.CustomerAddress = "Pune";
            Console.WriteLine($"Modified Address: {customer.CustomerAddress}");

            // User clicks 'Cancel'
            service.CancelChanges(customer);
            Console.WriteLine($"Address after Cancel: {customer.CustomerAddress}");

            // 4. FLEXIBLE VALIDATION
            Console.WriteLine("\nScenario 3: Validation Failure");
            var invalidCustomer = new Customer(new CustomerValidationStrategy())
            {
                CustomerName = "Bad Record",
                Type = CustomerType.Customer
                // Missing BillAmount, Phone, etc.
            };

            try
            {
                service.SaveCustomer(invalidCustomer);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Validation caught the error: {ex.Message}");
            }

            Console.WriteLine("\nDemo complete. Press any key to exit.");
        }
    }
}
