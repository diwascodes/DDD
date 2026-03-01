using System;
using Xunit;
using Shouldly;
using Moq;
using CoolShop.Domain;
using CoolShop.Application;
using CoolShop.Data;

namespace CoolShop.Tests.Application
{
    public class ApplicationTests
    {
        [Fact]
        public void Should_Save_Customer_When_Validation_Passes()
        {
            // Arrange
            var repoMock = new Mock<ICustomerRepository>();
            var service = new CustomerService(repoMock.Object);
            
            var customer = new Customer(new LeadValidationStrategy())
            {
                CustomerName = "Test",
                PhoneNumber = "123"
            };

            Customer savedCustomer = null;

            // CCTV Mode: Capture the argument sent to the repository
            repoMock.Setup(r => r.Add(It.IsAny<Customer>()))
                    .Callback<Customer>(c => savedCustomer = c);

            // Act
            service.SaveCustomer(customer);

            // Assert
            repoMock.Verify(r => r.Add(It.IsAny<Customer>()), Times.Once);
            savedCustomer.ShouldNotBeNull();
            savedCustomer.CustomerName.ShouldBe("Test");
        }

        [Fact]
        public void Should_Not_Call_Repo_When_Validation_Fails()
        {
            // Arrange
            var repoMock = new Mock<ICustomerRepository>();
            var service = new CustomerService(repoMock.Object);
            
            var invalidCustomer = new Customer(new LeadValidationStrategy()); // Missing data

            // Act
            try { service.SaveCustomer(invalidCustomer); } catch { }

            // Assert
            repoMock.Verify(r => r.Add(It.IsAny<Customer>()), Times.Never);
        }
    }
}
