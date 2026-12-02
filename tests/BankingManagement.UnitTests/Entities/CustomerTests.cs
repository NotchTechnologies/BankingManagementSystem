using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BankingManagement.Domain.Entities;
using BankingManagement.Domain.Enums;
using BankingManagement.Domain.ValueObjects;

namespace BankingManagement.UnitTests.Entities
{
    public class CustomerTests
    {
        private static Customer CreateCustomer()
        {
            return Customer.Create(
                CustomerId.New(),
                CustomerNumber.From("CUST00000001"),
                "Nagendra",
                "Babu",
                EmailAddress.From("nagendra@example.com"),
                PhoneNumber.From("+919876543210"));
        }

        [Fact]
        public void Create_ShouldCreateCustomer_WhenDetailsAreValid()
        {
            var customer = CreateCustomer();

            Assert.NotNull(customer.Id);
            Assert.Equal("CUST00000001", customer.CustomerNumber.Value);
            Assert.Equal("Nagendra", customer.FirstName);
            Assert.Equal("Babu", customer.LastName);
            Assert.Equal("nagendra@example.com", customer.Email.Value);
            Assert.Equal("+919876543210", customer.PhoneNumber.Value);
        }

        [Fact]
        public void Create_ShouldSetInitialStatusToPendingVerification()
        {
            var customer = CreateCustomer();

            Assert.Equal(
                CustomerStatus.PendingVerification,
                customer.Status);
        }

        [Fact]
        public void Create_ShouldTrimCustomerNames()
        {
            var customer = Customer.Create(
                CustomerId.New(),
                CustomerNumber.From("CUST00000002"),
                "  Nagendra  ",
                "  Babu  ",
                EmailAddress.From("nagendra@example.com"),
                PhoneNumber.From("+919876543210"));

            Assert.Equal("Nagendra", customer.FirstName);
            Assert.Equal("Babu", customer.LastName);
        }

        [Fact]
        public void Create_ShouldThrowException_WhenFirstNameIsEmpty()
        {
            Assert.Throws<ArgumentException>(() =>
                Customer.Create(
                    CustomerId.New(),
                    CustomerNumber.From("CUST00000003"),
                    "",
                    "Babu",
                    EmailAddress.From("nagendra@example.com"),
                    PhoneNumber.From("+919876543210")));
        }

        [Fact]
        public void Activate_ShouldChangeStatusToActive()
        {
            var customer = CreateCustomer();

            customer.Activate();

            Assert.Equal(CustomerStatus.Active, customer.Status);
            Assert.NotNull(customer.UpdatedAt);
        }

        [Fact]
        public void Activate_ShouldThrowException_WhenAlreadyActive()
        {
            var customer = CreateCustomer();
            customer.Activate();

            Assert.Throws<InvalidOperationException>(
                customer.Activate);
        }

        [Fact]
        public void Suspend_ShouldChangeStatusToSuspended()
        {
            var customer = CreateCustomer();
            customer.Activate();

            customer.Suspend();

            Assert.Equal(CustomerStatus.Suspended, customer.Status);
        }

        [Fact]
        public void Suspend_ShouldThrowException_WhenNotActive()
        {
            var customer = CreateCustomer();

            Assert.Throws<InvalidOperationException>(
                customer.Suspend);
        }

        [Fact]
        public void Close_ShouldChangeStatusToClosed()
        {
            var customer = CreateCustomer();

            customer.Close();

            Assert.Equal(CustomerStatus.Closed, customer.Status);
        }

        [Fact]
        public void Activate_ShouldThrowException_WhenCustomerIsClosed()
        {
            var customer = CreateCustomer();
            customer.Close();

            Assert.Throws<InvalidOperationException>(
                customer.Activate);
        }

        [Fact]
        public void Close_ShouldThrowException_WhenAlreadyClosed()
        {
            var customer = CreateCustomer();
            customer.Close();

            Assert.Throws<InvalidOperationException>(
                customer.Close);
        }

        [Fact]
        public void Activate_ShouldAllowReactivation_WhenSuspended()
        {
            var customer = CreateCustomer();
            customer.Activate();
            customer.Suspend();

            customer.Activate();

            Assert.Equal(CustomerStatus.Active, customer.Status);
        }

        [Fact]
        public void UpdateName_ShouldUpdateCustomerName()
        {
            var customer = CreateCustomer();

            customer.UpdateName("Venkata", "Nagendra");

            Assert.Equal("Venkata", customer.FirstName);
            Assert.Equal("Nagendra", customer.LastName);
            Assert.NotNull(customer.UpdatedAt);
        }

        [Fact]
        public void UpdateName_ShouldNotModifyAnyName_WhenLastNameIsInvalid()
        {
            // Arrange
            var customer = CreateCustomer();

            var originalFirstName = customer.FirstName;
            var originalLastName = customer.LastName;

            // Act
            Assert.Throws<ArgumentException>(() =>
                customer.UpdateName("UpdatedName", ""));

            // Assert
            Assert.Equal(originalFirstName, customer.FirstName);
            Assert.Equal(originalLastName, customer.LastName);
        }

        [Fact]
        public void UpdateEmail_ShouldUpdateCustomerEmail()
        {
            var customer = CreateCustomer();

            customer.UpdateEmail(
                EmailAddress.From("newemail@example.com"));

            Assert.Equal("newemail@example.com", customer.Email.Value);
        }

        [Fact]
        public void UpdatePhoneNumber_ShouldUpdateCustomerPhone()
        {
            var customer = CreateCustomer();

            customer.UpdatePhoneNumber(
                PhoneNumber.From("+919876543211"));

            Assert.Equal("+919876543211", customer.PhoneNumber.Value);
        }

        [Fact]
        public void UpdateName_ShouldThrowException_WhenCustomerIsClosed()
        {
            var customer = CreateCustomer();
            customer.Close();

            Assert.Throws<InvalidOperationException>(
                () => customer.UpdateName("New", "Name"));
        }

        [Fact]
        public void UpdateEmail_ShouldThrowException_WhenCustomerIsClosed()
        {
            var customer = CreateCustomer();
            customer.Close();

            Assert.Throws<InvalidOperationException>(
                () => customer.UpdateEmail(
                    EmailAddress.From("new@example.com")));
        }

        [Fact]
        public void UpdatePhoneNumber_ShouldThrowException_WhenCustomerIsClosed()
        {
            var customer = CreateCustomer();
            customer.Close();

            Assert.Throws<InvalidOperationException>(
                () => customer.UpdatePhoneNumber(
                    PhoneNumber.From("+919876543211")));
        }
    }
}