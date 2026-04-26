using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_46_EF04.Models
{
    public class Branch
    {
        public int Id { get; set; }
        public string BranchCode { get; set; } // Unique identifier e.g., "B001"
        public string Location { get; set; }
        public Manager Manager { get; set; }
        public List<Account> Accounts { get; set; } = new();
    }
}
