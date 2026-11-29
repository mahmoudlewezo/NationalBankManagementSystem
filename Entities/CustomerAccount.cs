using System;
using System.Collections.Generic;
using System.Text;

using NationalBankManagementSystem.Enums;

namespace NationalBankManagementSystem.Entities
{
    public class CustomerAccount
    {
        // Foreign Keys

        public int CustomerId { get; set; }

        public string AccountNumber { get; set; }

        // Relationship Attributes

        public OwnershipRole OwnershipType { get; set; }

        public DateTime OwnershipStartDate { get; set; }

        // Navigation Properties

        public Customer Customer { get; set; }

        public Account Account { get; set; }
    }
}
