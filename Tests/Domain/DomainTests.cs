using System;
using Xunit;
using Shouldly;
using CoolShop.Domain;

namespace CoolShop.Tests.Domain
{
    public class DomainTests
    {
        [Fact]
        public void Lead_Must_Have_Name_and_Phone()
        {
            var lead = new Customer(new LeadValidationStrategy())
            {
                CustomerName = "John",
                PhoneNumber = "123"
            };

            Should.NotThrow(() => lead.Validate());
        }

        [Fact]
        public void Customer_Must_Have_All_Fields()
        {
            var customer = new Customer(new CustomerValidationStrategy())
            {
                CustomerName = "Jane",
                PhoneNumber = "987",
                BillAmount = 100,
                BillDate = DateTime.Now,
                CustomerAddress = "Mumbai"
            };

            Should.NotThrow(() => customer.Validate());
        }

        [Fact]
        public void Memento_Should_Restore_State_After_Cancel()
        {
            var customer = new Customer(new CustomerValidationStrategy()) { CustomerName = "A" };
            customer.SaveState();
            
            customer.CustomerName = "B";
            customer.Revert();

            customer.CustomerName.ShouldBe("A");
        }

        [Fact]
        public void Customer_Name_Should_Not_Contain_Numbers()
        {
            // Arrange (RED phase: Write the test first)
            var customer = new Customer(new LeadValidationStrategy())
            {
                CustomerName = "John123", // Has numbers
                PhoneNumber = "1234567890"
            };

            // Act & Assert
            // This test will FAIL currently because we haven't implemented the check yet.
            Should.Throw<ArgumentException>(() => customer.Validate())
                .Message.ShouldBe("Customer Name cannot contain numbers.");
        }
    }
}
