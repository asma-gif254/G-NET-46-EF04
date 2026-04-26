using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_46_EF04.Models
{
    public enum CustomerType { Individual, Business }
    public enum AccountType { Checking, Savings, Business }
    public enum OwnershipRole { Primary, CoHolder }
    public class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string NationalId { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; }
        public CustomerType Type { get; set; }
        public List<CustomerAccount> CustomerAccounts { get; set; } = new();
    }
}
