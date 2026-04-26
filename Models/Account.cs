using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_46_EF04.Models
{
    public class Account
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; }
        public AccountType Type { get; set; }
        public bool IsActive { get; set; } = true;
        public int BranchId { get; set; }
        public Branch Branch { get; set; }
        public List<CustomerAccount> CustomerAccounts { get; set; } = new();
    }
}
