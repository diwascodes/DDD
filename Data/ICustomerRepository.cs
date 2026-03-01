using System.Collections.Generic;

namespace CoolShop.Data
{
    public interface ICustomerRepository
    {
        void Add(CoolShop.Domain.Customer customer);
        void Update(CoolShop.Domain.Customer customer);
        void Delete(string phoneNumber); // PhoneNumber as a unique identifier for this simple phase
        CoolShop.Domain.Customer GetByPhone(string phoneNumber);
        IEnumerable<CoolShop.Domain.Customer> GetAll();
    }
}
