using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace NationalBankManagementSystem.Entities
{
    public class Branch
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public string PhoneNumber { get; set; }

        // Navigation Properties

        public Manager Manager { get; set; }

        public ICollection<Account> Accounts { get; set; }
            = new List<Account>();
    }
}
