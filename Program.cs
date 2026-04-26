namespace G_NET_46_EF04
{
    public class Program
    {
        static void Main(string[] args)
        {
            using var db = new BankContext();
            db.Database.EnsureCreated(); // Applies migrations/seeds

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== National Bank Management System ===");
                Console.WriteLine("1. Add New Customer");
                Console.WriteLine("2. Open New Account");
                Console.WriteLine("3. Toggle Account Status");
                Console.WriteLine("4. Remove Account from Customer");
                Console.WriteLine("5. List All Customers & Accounts");
                Console.WriteLine("0. Exit");
                Console.Write("\nSelect an option: ");

                string choice = Console.ReadLine();
                try
                {
                    switch (choice)
                    {
                        case "1": AddCustomer(db); break;
                        case "2": OpenAccount(db); break;
                        case "3": ToggleStatus(db); break;
                        case "4": RemoveAccount(db); break;
                        case "5": ListCustomers(db); break;
                        case "0": return;
                        default: Console.WriteLine("Invalid selection."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }

                Console.WriteLine("\nPress any key to return to menu...");
                Console.ReadKey();
            }
        }

        static void AddCustomer(BankContext db)
        {
            Console.Write("Full Name: "); string name = Console.ReadLine();
            Console.Write("National ID: "); string nid = Console.ReadLine();
            Console.Write("DOB (yyyy-mm-dd): "); DateTime dob = DateTime.Parse(Console.ReadLine());
            Console.Write("Customer Type (0 for Individual, 1 for Business): ");
            int type = int.Parse(Console.ReadLine());

            db.Customers.Add(new Customer
            {
                FullName = name,
                NationalId = nid,
                DateOfBirth = dob,
                Type = (CustomerType)type
            });
            db.SaveChanges();
            Console.WriteLine("Customer added successfully!");
        }

        static void ListCustomers(BankContext db)
        {
            var customers = db.Customers
                .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
                .ToList();

            Console.WriteLine("\nID | Name | National ID | Accounts");
            Console.WriteLine(new string('-', 50));
            foreach (var c in customers)
            {
                var accs = string.Join(", ", c.CustomerAccounts.Select(a => $"{a.Account.AccountNumber} ({a.Role})"));
                Console.WriteLine($"{c.Id} | {c.FullName} | {c.NationalId} | [{accs}]");
            }
        }
}
}
