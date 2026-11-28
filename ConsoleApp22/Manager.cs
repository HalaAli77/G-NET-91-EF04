using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp22
{
    public class Manager
        {
            public int Id { get; set; }
            public string FullName { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }
            public DateTime HireDate { get; set; }
            public Branch Branch { get; set; }
        }

        public class Branch
        {
            public string Code { get; set; }
            public string Name { get; set; }
            public string Address { get; set; }
            public string PhoneNumber { get; set; }
            public int ManagerId { get; set; }
            public Manager Manager { get; set; }
            public List<Account> Accounts { get; set; } = new();
        }

        public class Customer
        {
            public int Id { get; set; }
            public string FullName { get; set; }
            public string NationalId { get; set; }
            public DateTime DateOfBirth { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }
            public string Address { get; set; }
            public CustomerType CustomerType { get; set; }
            public List<CustomerAccount> CustomerAccounts { get; set; } = new();
        }

        public class Account
        {
            public string AccountNumber { get; set; }
            public decimal CurrentBalance { get; set; }
            public AccountType AccountType { get; set; }
            public DateTime OpeningDate { get; set; }
            public string BranchCode { get; set; }
            public Branch Branch { get; set; }
            public List<CustomerAccount> CustomerAccounts { get; set; } = new();
            public List<Transaction> Transactions { get; set; } = new();
        }

        public class CustomerAccount
        {
            public int CustomerId { get; set; }
            public Customer Customer { get; set; }
            public string AccountNumber { get; set; }
            public Account Account { get; set; }
            public OwnershipType OwnershipType { get; set; }
            public DateTime OwnershipStartDate { get; set; }
            public AccountStatus AccountStatus { get; set; }
        }

        public class Transaction
        {
            public int TransactionNumber { get; set; }
            public DateTime TransactionDate { get; set; }
            public decimal Amount { get; set; }
            public TransactionType TransactionType { get; set; }
            public string Note { get; set; }
            public string AccountNumber { get; set; }
            public Account Account { get; set; }
        }
    }

