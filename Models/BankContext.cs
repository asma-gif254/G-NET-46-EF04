using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_46_EF04.Models
{
    public class BankContext : DbContext
    {
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=NationalBankDB;Trusted_Connection=True;");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Composite Key for Many-to-Many
            modelBuilder.Entity<CustomerAccount>()
                .HasKey(ca => new { ca.CustomerId, ca.AccountId });

            // Seeding Data
            modelBuilder.Entity<Branch>().HasData(
                new Branch { Id = 1, BranchCode = "MAIN-01", Location = "Downtown HQ" },
                new Branch { Id = 2, BranchCode = "SUB-02", Location = "North Side" }
            );

            modelBuilder.Entity<Manager>().HasData(
                new Manager { Id = 1, Name = "Alice Johnson", BranchId = 1 },
                new Manager { Id = 2, Name = "Bob Smith", BranchId = 2 }
            );
        }
    }
}
