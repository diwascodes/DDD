using System;
using System.Collections.Generic;
using System.Linq;

namespace CoolShop.Domain
{
    public enum CustomerType
    {
        Lead,
        Customer
    }

    public class CustomerTarget
    {
        public string CustomerName { get; set; }
        public string PhoneNumber { get; set; }
        public decimal BillAmount { get; set; }
        public DateTime BillDate { get; set; }
        public string CustomerAddress { get; set; }
        public CustomerType Type { get; set; }
    }

    public class Customer
    {
        // Data members
        private string _customerName;
        private string _phoneNumber;
        private decimal _billAmount;
        private DateTime _billDate;
        private string _customerAddress;
        private CustomerType _type;

        // Memento for Undo/Cancel
        private CustomerTarget _memento;

        private readonly IValidationStrategy _validationStrategy;

        public Customer(IValidationStrategy validationStrategy)
        {
            _validationStrategy = validationStrategy;
        }

        public string CustomerName
        {
            get => _customerName;
            set { _customerName = value; }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set { _phoneNumber = value; }
        }

        public decimal BillAmount
        {
            get => _billAmount;
            set { _billAmount = value; }
        }

        public DateTime BillDate
        {
            get => _billDate;
            set { _billDate = value; }
        }

        public string CustomerAddress
        {
            get => _customerAddress;
            set { _customerAddress = value; }
        }

        public CustomerType Type
        {
            get => _type;
            set { _type = value; }
        }

        // Validation logic
        public void Validate()
        {
            _validationStrategy.Validate(this);
        }

        // Memento Pattern Implementation
        public void SaveState()
        {
            _memento = new CustomerTarget
            {
                CustomerName = this.CustomerName,
                PhoneNumber = this.PhoneNumber,
                BillAmount = this.BillAmount,
                BillDate = this.BillDate,
                CustomerAddress = this.CustomerAddress,
                Type = this.Type
            };
        }

        public void Revert()
        {
            if (_memento != null)
            {
                this.CustomerName = _memento.CustomerName;
                this.PhoneNumber = _memento.PhoneNumber;
                this.BillAmount = _memento.BillAmount;
                this.BillDate = _memento.BillDate;
                this.CustomerAddress = _memento.CustomerAddress;
                this.Type = _memento.Type;
            }
        }
    }

    public interface IValidationStrategy
    {
        void Validate(Customer customer);
    }

    public class LeadValidationStrategy : IValidationStrategy
    {
        public void Validate(Customer customer)
        {
            if (string.IsNullOrEmpty(customer.CustomerName))
                throw new ArgumentException("Lead Name is required");
            if (string.IsNullOrEmpty(customer.PhoneNumber))
                throw new ArgumentException("Lead Phone Number is required");

            // GREEN phase: Implement the logic to pass the test
            if (customer.CustomerName.Any(char.IsDigit))
                throw new ArgumentException("Customer Name cannot contain numbers.");
        }
    }

    public class CustomerValidationStrategy : IValidationStrategy
    {
        public void Validate(Customer customer)
        {
            if (string.IsNullOrEmpty(customer.CustomerName))
                throw new ArgumentException("Customer Name is required");
            if (string.IsNullOrEmpty(customer.PhoneNumber))
                throw new ArgumentException("Customer Phone Number is required");

            // GREEN phase: Implement the logic to pass the test
            if (customer.CustomerName.Any(char.IsDigit))
                throw new ArgumentException("Customer Name cannot contain numbers.");

            if (customer.BillAmount <= 0)
                throw new ArgumentException("Bill Amount is required");
            if (customer.BillDate == default)
                throw new ArgumentException("Bill Date is required");
            if (string.IsNullOrEmpty(customer.CustomerAddress))
                throw new ArgumentException("Customer Address is required");
        }
    }
}
