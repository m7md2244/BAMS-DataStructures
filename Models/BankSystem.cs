using BankAccountManagementSystem.Enums;
using BankAccountManagementSystem.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountManagementSystem.Models
{
    public class BankSystem
    {
        public Customer[] Customers;
        public int CustomerCount;

        public Account[] Accounts;
        public int AccountCount;

        public Transaction[] Transactions;
        public int TransactionCount;

        public BankSystem()
        {
            Customers = new Customer[100];
            CustomerCount = 0;

            Accounts = new Account[100];
            AccountCount = 0;

            Transactions = new Transaction[200];
            TransactionCount = 0;
        }


        public void AddCustomer(Customer customer)
        {
            Customers[CustomerCount] = customer;
            CustomerCount++;
        }

        public void AddAccount(Account account)
        {
            Accounts[AccountCount] = account;
            AccountCount++;
        }


        public void AddTransaction(Transaction transaction)
        {
            Transactions[TransactionCount] = transaction;
            TransactionCount++;
        }


        public Account FindAccountById(int accountId)
        {
            for (int i = 0; i < AccountCount; i++)
            {
                if (Accounts[i].AccountId == accountId)
                    return Accounts[i];
            }

            return null;
        }
        public void LoadData()
        {
            FileManager.LoadCustomers(Customers, ref CustomerCount);
            FileManager.LoadAccounts(Accounts, ref AccountCount);
            FileManager.LoadTransactions(Transactions, ref TransactionCount);
        }

        public void SaveData()
        {
            FileManager.SaveCustomers(Customers, CustomerCount);
            FileManager.SaveAccounts(Accounts, AccountCount);
            FileManager.SaveTransactions(Transactions, TransactionCount);

        }

        public bool FreezeAccount(int accountId)
        {
            Account account = FindAccountById(accountId);

            if (account == null)
                return false;

            account.Status = AccountStatus.Frozen;
            return true;
        }

        public bool UnfreezeAccount(int accountId)
        {
            Account account = FindAccountById(accountId);

            if (account == null)
                return false;

            account.Status = AccountStatus.Active;
            return true;
        }
    }
}
