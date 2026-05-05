using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_12_EF04.Models
{
    public class CustomerAccount
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public int AccountId { get; set; }
        public Account Account { get; set; }

        public DateTime OwnershipDate { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
    }
}
