using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_12_EF04.Models
{
    public class Account
    {
        public int AccountId { get; set; }
        public string AccountNumber { get; set; }
        public string AccountType { get; set; }
        public DateTime OpenDate { get; set; }
        public decimal Balance { get; set; }

        public int BranchId { get; set; }
        public Branch Branch { get; set; }

        public ICollection<CustomerAccount> CustomerAccounts { get; set; }
    }
}
