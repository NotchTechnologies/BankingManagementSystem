using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BankingManagement.Domain.ValueObjects;

namespace BankingManagement.UnitTests.ValueObjects
{
    public class CustomerIdTests
    {
        [Fact]
        public void New_ShouldGenerateNonEmptyGuid()
        {
            // Act
            var customerId = CustomerId.New();

            // Assert
            Assert.NotEqual(Guid.Empty, customerId.Value);
        }

        [Fact]
        public void New_ShouldGenerateUniqueIds()
        {
            // Act
            var first = CustomerId.New();
            var second = CustomerId.New();

            // Assert
            Assert.NotEqual(first, second);
        }

        [Fact]
        public void From_ShouldCreateCustomerId_WhenGuidIsValid()
        {
            // Arrange
            var guid = Guid.NewGuid();

            // Act
            var customerId = CustomerId.From(guid);

            // Assert
            Assert.Equal(guid, customerId.Value);
        }

        [Fact]
        public void From_ShouldThrowException_WhenGuidIsEmpty()
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(
                () => CustomerId.From(Guid.Empty));
        }

        [Fact]
        public void CustomerIds_ShouldBeEqual_WhenValuesAreSame()
        {
            // Arrange
            var guid = Guid.NewGuid();

            // Act
            var first = CustomerId.From(guid);
            var second = CustomerId.From(guid);

            // Assert
            Assert.Equal(first, second);
        }
    }
}