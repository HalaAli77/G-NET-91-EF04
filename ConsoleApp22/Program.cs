using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace ConsoleApp22
{
   
class Program
        {
            static void Main()
            {
                using var db = new AppDbContext();

                while (true)
                {
                    Console.Clear();
                    ShowMenu();
                    string choice = Console.ReadLine();

                    if (choice == "0")
                    {
                        db.Database.CloseConnection();
                        Console.WriteLine("Goodbye!");
                        break;
                    }

                    try
                    {
                        switch (choice)
                        {
                            case "1": AddCustomer(db); break;
                            case "2": OpenAccount(db); break;
                            case "3": UpdateAccountStatus(db); break;
                            case "4": RemoveAccountFromCustomer(db); break;
                            case "5": ListCustomers(db); break;
                            default: Console.WriteLine("Invalid choice, please pick a number from the menu."); break;
                        }
                    }
                    catch (Exception ex)
                    {
                        db.ChangeTracker.Clear();
                        Console.WriteLine("Something went wrong: " + (ex.InnerException?.Message ?? ex.Message));
                    }

                    Console.WriteLine();
                    Console.WriteLine("Press any key to return to the menu...");
                    Console.ReadKey();
                }
            }

            static void ShowMenu()
            {
                Console.WriteLine("========================================");
                Console.WriteLine("    National Bank - Management");
                Console.WriteLine("========================================");
                Console.WriteLine("  1) Add a new Customer");
                Console.WriteLine("  2) Open a new Account for a Customer");
                Console.WriteLine("  3) Update Account Status (Active / Closed)");
                Console.WriteLine("  4) Remove an Account from a Customer");
                Console.WriteLine("  5) List all Customers (with accounts)");
                Console.WriteLine("  0) Exit");
                Console.WriteLine("----------------------------------------");
                Console.Write("  Enter choice: ");
            }

            static string ReadText(string label)
            {
                while (true)
                {
                    Console.Write(label);
                    string input = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(input))
                        return input.Trim();
                    Console.WriteLine("This field cannot be empty, try again.");
                }
            }

            static string ReadDigits(string label)
            {
                while (true)
                {
                    string input = ReadText(label);
                    if (input.All(char.IsDigit))
                        return input;
                    Console.WriteLine("Digits only, try again.");
                }
            }

            static string ReadEmail(string label)
            {
                while (true)
                {
                    string input = ReadText(label);
                    if (input.Contains('@') && input.Contains('.'))
                        return input;
                    Console.WriteLine("Please enter a valid email.");
                }
            }

            static int ReadInt(string label)
            {
                while (true)
                {
                    Console.Write(label);
                    if (int.TryParse(Console.ReadLine(), out int value))
                        return value;
                    Console.WriteLine("Please enter a valid number.");
                }
            }

            static int ReadChoice(string label, int max)
            {
                while (true)
                {
                    int value = ReadInt(label);
                    if (value >= 1 && value <= max)
                        return value;
                    Console.WriteLine($"Please choose a number between 1 and {max}.");
                }
            }

            static DateTime ReadDate(string label)
            {
                while (true)
                {
                    Console.Write(label);
                    string input = Console.ReadLine();
                    if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date) && date < DateTime.Today)
                        return date;
                    Console.WriteLine("Please enter a valid past date like 2000-01-25.");
                }
            }

            static void AddCustomer(AppDbContext db)
            {
                Console.WriteLine("--- Add New Customer ---");
                string fullName = ReadText("Full Name      : ");
                string nationalId = ReadDigits("National ID    : ");

                if (db.Customers.Any(c => c.NationalId == nationalId))
                {
                    Console.WriteLine("A customer with this National ID already exists.");
                    return;
                }

                DateTime dateOfBirth = ReadDate("Date of Birth  : (yyyy-MM-dd) ");
                string email = ReadEmail("Email          : ");
                string phone = ReadDigits("Phone          : ");
                string address = ReadText("Address        : ");

                Console.WriteLine("Customer Type:");
                Console.WriteLine("    1) Individual");
                Console.WriteLine("    2) Business");
                int type = ReadChoice("  Choice: ", 2);

                var customer = new Customer
                {
                    FullName = fullName,
                    NationalId = nationalId,
                    DateOfBirth = dateOfBirth,
                    Email = email,
                    PhoneNumber = phone,
                    Address = address,
                    CustomerType = (CustomerType)(type - 1)
                };

                db.Customers.Add(customer);
                db.SaveChanges();
                Console.WriteLine();
                Console.WriteLine($"Customer created successfully. CustomerId = {customer.Id}");
            }

            static void OpenAccount(AppDbContext db)
            {
                Console.WriteLine("--- Open New Account ---");
                string accountNumber = ReadText("Account Number : ");

                Console.WriteLine("Account Type:");
                Console.WriteLine("    1) Savings");
                Console.WriteLine("    2) Current");
                Console.WriteLine("    3) Business");
                int type = ReadChoice("  Choice: ", 3);

                string branchCode = ReadText("Branch Code    : ");
                int customerId = ReadInt("Customer Id    : ");

                Console.WriteLine("Ownership Role:");
                Console.WriteLine("    1) Primary");
                Console.WriteLine("    2) CoHolder");
                int role = ReadChoice("  Choice: ", 2);

                Console.WriteLine($"Validating branch '{branchCode}' and customer #{customerId}...");

                if (!db.Branches.Any(b => b.Code == branchCode))
                {
                    Console.WriteLine($"Branch '{branchCode}' does not exist.");
                    return;
                }

                if (!db.Customers.Any(c => c.Id == customerId))
                {
                    Console.WriteLine($"Customer #{customerId} does not exist.");
                    return;
                }

                var account = db.Accounts.Find(accountNumber);
                if (account == null)
                {
                    account = new Account
                    {
                        AccountNumber = accountNumber,
                        AccountType = (AccountType)(type - 1),
                        CurrentBalance = 0,
                        OpeningDate = DateTime.Now,
                        BranchCode = branchCode
                    };
                    db.Accounts.Add(account);
                }
                else if (db.CustomerAccounts.Any(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId))
                {
                    Console.WriteLine("This customer is already linked to this account.");
                    return;
                }

                db.CustomerAccounts.Add(new CustomerAccount
                {
                    CustomerId = customerId,
                    AccountNumber = accountNumber,
                    OwnershipType = (OwnershipType)(role - 1),
                    OwnershipStartDate = DateTime.Now,
                    AccountStatus = AccountStatus.Active
                });

                db.SaveChanges();
                Console.WriteLine($"Account '{accountNumber}' created and linked to customer {customerId} as {(OwnershipType)(role - 1)} owner.");
            }

            static void UpdateAccountStatus(AppDbContext db)
            {
                Console.WriteLine("--- Update Account Status ---");
                string accountNumber = ReadText("Account Number : ");
                int customerId = ReadInt("Customer Id    : ");

                var link = db.CustomerAccounts.Find(customerId, accountNumber);
                if (link == null)
                {
                    Console.WriteLine("No account found for this customer and account number.");
                    return;
                }

                Console.WriteLine("New Status:");
                Console.WriteLine("    1) Active");
                Console.WriteLine("    2) Closed");
                int status = ReadChoice("  Choice: ", 2);

                link.AccountStatus = (AccountStatus)(status - 1);
                db.SaveChanges();
                Console.WriteLine($"Status updated to {link.AccountStatus}.");
            }

            static void RemoveAccountFromCustomer(AppDbContext db)
            {
                Console.WriteLine("--- Remove Account From Customer ---");
                string accountNumber = ReadText("Account Number : ");
                int customerId = ReadInt("Customer Id    : ");

                var link = db.CustomerAccounts.Find(customerId, accountNumber);
                if (link == null)
                {
                    Console.WriteLine("No account found for this customer and account number.");
                    return;
                }

                db.CustomerAccounts.Remove(link);

                bool lastOwner = !db.CustomerAccounts.Any(ca => ca.AccountNumber == accountNumber && ca.CustomerId != customerId);
                if (lastOwner)
                {
                    var account = db.Accounts.Find(accountNumber);
                    if (account != null)
                        db.Accounts.Remove(account);
                }

                db.SaveChanges();
                Console.WriteLine();
                Console.WriteLine("  Ownership link deleted.");
                if (lastOwner)
                    Console.WriteLine($"      That was the last owner - account '{accountNumber}' was also removed.");
            }

            static void ListCustomers(AppDbContext db)
            {
                Console.WriteLine("--- All Customers ---");
                Console.WriteLine();

                var customers = db.Customers
                    .Include(c => c.CustomerAccounts)
                        .ThenInclude(ca => ca.Account)
                            .ThenInclude(a => a.Branch)
                    .ToList();

                if (customers.Count == 0)
                {
                    Console.WriteLine("  No customers yet.");
                    return;
                }

                foreach (var customer in customers)
                {
                    Console.WriteLine($"  #{customer.Id} {customer.FullName} ({customer.CustomerType})");

                    if (customer.CustomerAccounts.Count == 0)
                    {
                        Console.WriteLine("      (no accounts)");
                        continue;
                    }

                    foreach (var ca in customer.CustomerAccounts)
                    {
                        Console.WriteLine($"      {ca.AccountNumber,-10} {ca.Account.AccountType,-9} Balance: {ca.Account.CurrentBalance,12:N2}   {ca.OwnershipType,-9} {ca.AccountStatus,-7} @ {ca.Account.Branch.Name}");
                    }
                }
            }
        }

    }
  