using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BankingManagement.Domain.Enums;
using BankingManagement.Domain.ValueObjects;

namespace BankingManagement.Domain.Entities
{

    public sealed class Customer
    {
        public CustomerId Id { get; private set; }

        public CustomerNumber CustomerNumber { get; private set; }

        public string FirstName { get; private set; }

        public string LastName { get; private set; }

        public EmailAddress Email { get; private set; }

        public PhoneNumber PhoneNumber { get; private set; }

        public CustomerStatus Status { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }

        public DateTimeOffset? UpdatedAt { get; private set; }

        private Customer(
            CustomerId id,
            CustomerNumber customerNumber,
            string firstName,
            string lastName,
            EmailAddress email,
            PhoneNumber phoneNumber)
        {
            Id = id;
            CustomerNumber = customerNumber;
            FirstName = NormalizeName(firstName, nameof(firstName));
            LastName = NormalizeName(lastName, nameof(lastName));
            Email = email;
            PhoneNumber = phoneNumber;

            Status = CustomerStatus.PendingVerification;
            CreatedAt = DateTimeOffset.UtcNow;
        }

        public static Customer Create(
            CustomerId id,
            CustomerNumber customerNumber,
            string firstName,
            string lastName,
            EmailAddress email,
            PhoneNumber phoneNumber)
        {
            ArgumentNullException.ThrowIfNull(id);
            ArgumentNullException.ThrowIfNull(customerNumber);
            ArgumentNullException.ThrowIfNull(email);
            ArgumentNullException.ThrowIfNull(phoneNumber);

            return new Customer(
                id,
                customerNumber,
                firstName,
                lastName,
                email,
                phoneNumber);
        }

        public void Activate()
        {
            if (Status == CustomerStatus.Closed)
            {
                throw new InvalidOperationException(
                    "A closed customer cannot be activated.");
            }

            if (Status == CustomerStatus.Active)
            {
                throw new InvalidOperationException(
                    "Customer is already active.");
            }

            Status = CustomerStatus.Active;
            UpdateTimestamp();
        }

        public void Suspend()
        {
            if (Status != CustomerStatus.Active)
            {
                throw new InvalidOperationException(
                    "Only active customers can be suspended.");
            }

            Status = CustomerStatus.Suspended;
            UpdateTimestamp();
        }

        public void Close()
        {
            if (Status == CustomerStatus.Closed)
            {
                throw new InvalidOperationException(
                    "Customer is already closed.");
            }

            Status = CustomerStatus.Closed;
            UpdateTimestamp();
        }

        private void UpdateTimestamp()
        {
            UpdatedAt = DateTimeOffset.UtcNow;
        }

        private static string NormalizeName(
            string value,
            string parameterName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(
                value, parameterName);

            var normalized = value.Trim();

            if (normalized.Length > 100)
            {
                throw new ArgumentException(
                    "Customer name cannot exceed 100 characters.",
                    parameterName);
            }

            return normalized;
        }


        public void UpdateName(string firstName, string lastName)
        {
            EnsureCustomerIsNotClosed();

            var normalizedFirstName =
                NormalizeName(firstName, nameof(firstName));

            var normalizedLastName =
                NormalizeName(lastName, nameof(lastName));

            FirstName = normalizedFirstName;
            LastName = normalizedLastName;

            UpdateTimestamp();
        }

        public void UpdateEmail(EmailAddress email)
        {
            EnsureCustomerIsNotClosed();

            ArgumentNullException.ThrowIfNull(email);

            Email = email;
            UpdateTimestamp();
        }

        public void UpdatePhoneNumber(PhoneNumber phoneNumber)
        {
            EnsureCustomerIsNotClosed();

            ArgumentNullException.ThrowIfNull(phoneNumber);

            PhoneNumber = phoneNumber;
            UpdateTimestamp();
        }

        private void EnsureCustomerIsNotClosed()
        {
            if (Status == CustomerStatus.Closed)
            {
                throw new InvalidOperationException(
                    "Closed customers cannot update their profiles.");
            }
        }
    }
}