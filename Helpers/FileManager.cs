using BankAccountManagementSystem.Enums;
using BankAccountManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.IO;  // For file handling )
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountManagementSystem.Helpers
{
    public class FileManager
    {
        public static void SaveCustomers(Customer[] customers, int count)
        {
            StreamWriter writer = new StreamWriter("Data/customers.txt");

            for (int i = 0; i < count; i++)
            {
                writer.WriteLine($"{customers[i].Id}|{customers[i].Name}|{customers[i].Phone}");
            }

            writer.Close();
        }

        public static void LoadCustomers(Customer[] customers, ref int count)
        {
            if (!File.Exists("Data/customers.txt"))
                return;

            string[] lines = File.ReadAllLines("Data/customers.txt");
            count = 0;

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('|');

                if (parts.Length < 3)
                    continue;

                Customer c = new Customer();
                c.Id = int.Parse(parts[0]);
                c.Name = parts[1];
                c.Phone = parts[2];

                customers[count] = c;
                count++;
            }
        }

        public static void SaveTransactions(Transaction[] transactions, int count)
        {
            StreamWriter writer = new StreamWriter("Data/transactions.txt");

            for (int i = 0; i < count; i++)
            {
                writer.WriteLine($"{transactions[i].TransactionId}|{transactions[i].AccountId}|{transactions[i].Type}|{transactions[i].Amount}|{transactions[i].Date}");
            }

            writer.Close();
        }

        public static void LoadTransactions(Transaction[] transactions, ref int count)
        {
            if (!File.Exists("Data/transactions.txt"))
                return;

            string[] lines = File.ReadAllLines("Data/transactions.txt");
            count = 0;

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('|');

                if (parts.Length < 5)
                    continue;

                Transaction transaction = new Transaction();
                transaction.TransactionId = int.Parse(parts[0]);
                transaction.AccountId = int.Parse(parts[1]);
                transaction.Type = (TransactionType)Enum.Parse(typeof(TransactionType), parts[2]);
                transaction.Amount = decimal.Parse(parts[3]);
                transaction.Date = DateTime.Parse(parts[4]);

                transactions[count] = transaction;
                count++;
            }
        }

        public static void SaveAccounts(Account[] accounts, int count)
        {
            StreamWriter writer = new StreamWriter("Data/accounts.txt");

            for (int i = 0; i < count; i++)
            {
                writer.WriteLine($"{accounts[i].AccountId}|{accounts[i].CustomerId}|{accounts[i].Balance}|{accounts[i].Status}|{accounts[i].Type}");
            }

            writer.Close();
        }

        public static void LoadAccounts(Account[] accounts, ref int count)
        {
            if (!File.Exists("Data/accounts.txt"))
                return;

            string[] lines = File.ReadAllLines("Data/accounts.txt");

            count = 0;

            foreach (string line in lines)
            {
                string[] parts = line.Split('|');

                Account acc = new Account();
                acc.AccountId = int.Parse(parts[0]);
                acc.CustomerId = int.Parse(parts[1]);
                acc.Balance = decimal.Parse(parts[2]);
                acc.Status = (AccountStatus)Enum.Parse(typeof(AccountStatus), parts[3]);
                acc.Type = (AccountType)Enum.Parse(typeof(AccountType), parts[4]);

                accounts[count] = acc;
                count++;
            }
        }
    }
}