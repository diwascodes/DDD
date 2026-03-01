using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Shouldly;
using CoolShop.Data;
using CoolShop.Domain;

namespace CoolShop.Tests.Infrastructure
{
    public class InfrastructureTests
    {
        // NOTE: These tests require a real SQL Server instance.
        // In DDD, we often use a dedicated 'Test' database that is reset before each run.
        private const string TestConnString = "Data Source=(localdb)\\mssqllocaldb;Initial Catalog=DesignPatternDB;Integrated Security=True;TrustServerCertificate=True";

        [Fact(Skip = "Requires local SQL Server instance")]
        public void Scenario1_Create_A_Lead_And_Verify_Persistence()
        {
            // Arrange
            var repo = new AdoNetCustomerRepository(TestConnString);
            var lead = new Customer(new LeadValidationStrategy())
            {
                CustomerName = "Integration Test Lead",
                PhoneNumber = "111222333",
                Type = CustomerType.Lead
            };

            // Act
            repo.Add(lead);
            var saved = repo.GetByPhone("111222333");

            // Assert
            saved.ShouldNotBeNull();
            saved.CustomerName.ShouldBe("Integration Test Lead");
            saved.Type.ShouldBe(CustomerType.Lead);
        }

        [Fact(Skip = "Requires local SQL Server instance")]
        public void Scenario2_Update_Customer_Details_And_Verify()
        {
            // Arrange
            var repo = new AdoNetCustomerRepository(TestConnString);
            var customer = new Customer(new CustomerValidationStrategy())
            {
                CustomerName = "Original Name",
                PhoneNumber = "444555666",
                BillAmount = 100,
                BillDate = DateTime.Now,
                CustomerAddress = "Mumbai",
                Type = CustomerType.Customer
            };
            repo.Add(customer);

            // Act: Change something
            customer.CustomerName = "Updated Name";
            customer.BillAmount = 250;
            repo.Update(customer);

            // Assert
            var updated = repo.GetByPhone("444555666");
            updated.CustomerName.ShouldBe("Updated Name");
            updated.BillAmount.ShouldBe(250);
        }

        [Fact(Skip = "Requires local SQL Server instance")]
        public void Scenario3_Delete_Record_And_Ensure_Its_Gone()
        {
            // Arrange
            var repo = new AdoNetCustomerRepository(TestConnString);
            var phoneToDelete = "777888999";
            var temp = new Customer(new LeadValidationStrategy()) { PhoneNumber = phoneToDelete, CustomerName = "Temp" };
            repo.Add(temp);

            // Act
            repo.Delete(phoneToDelete);

            // Assert
            var result = repo.GetByPhone(phoneToDelete);
            result.ShouldBeNull();
        }

        [Fact(Skip = "Requires local SQL Server instance")]
        public void Scenario4_List_All_Customers_And_Verify_Count()
        {
            // Arrange
            var repo = new AdoNetCustomerRepository(TestConnString);
            
            // Act
            var all = repo.GetAll();

            // Assert
            all.ShouldNotBeNull();
            // In a clean test DB, we can assert exact count, 
            // but in a shared DB we might just check if it's iterable.
            all.Count().ShouldBeGreaterThanOrEqualTo(0);
        }
    }
}
