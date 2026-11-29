using System;
using System.Collections.Generic;
using System.Text;

namespace NationalBankManagementSystem.Entities
{
    public class BankTransaction
    {
        public int TransactionNumber { get; set; }

        public DateTime TransactionDate { get; set; }

        public decimal Amount { get; set; }

        public string TransactionType { get; set; }

        public string Note { get; set; }

        // Foreign Key

        public string AccountNumber { get; set; }

        // Navigation Property

        public Account Account { get; set; }
    }
}
