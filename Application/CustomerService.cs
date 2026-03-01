using CoolShop.Domain;
using CoolShop.Data;
using System.Collections.Generic;

namespace CoolShop.Application
{
    public class CustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public void SaveCustomer(Customer customer)
        {
            // 1. Perform Domain Validation
            customer.Validate();

            // 2. Persist using Repository
            // Check if exists for update vs add (simplified)
            _repository.Add(customer);
            
            // 3. Save state for potential future reverts during session
            customer.SaveState();
        }

        public void CancelChanges(Customer customer)
        {
            // Revert the domain object to its last saved state
            customer.Revert();
        }
    }
}
