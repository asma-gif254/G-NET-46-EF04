using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_46_EF04.Models
{
    public class CustomerAccount
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public int AccountId { get; set; }
        public Account Account { get; set; }
        public OwnershipRole Role { get; set; }
    }
}
