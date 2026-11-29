using System;
using System.Collections.Generic;
using System.Text;

using NationalBankManagementSystem.Enums;

namespace NationalBankManagementSystem.Entities
{
    public class Account
    {
        public string AccountNumber { get; set; }

        public decimal CurrentBalance { get; set; }

        public AccountType AccountType { get; set; }

        public DateTime OpeningDate { get; set; }

        public AccountStatus AccountStatus { get; set; }

        // Foreign Key

        public string BranchCode { get; set; }

        // Navigation Properties

        public Branch Branch { get; set; }

        public ICollection<CustomerAccount> CustomerAccounts { get; set; }
            = new List<CustomerAccount>();

        public ICollection<BankTransaction> Transactions { get; set; }
            = new List<BankTransaction>();
    }
}