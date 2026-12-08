using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankAccountManagementSystem.Enums;

namespace BankAccountManagementSystem.Models
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public int AccountId { get; set; }
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }

        public Transaction()
        {
        }

        public Transaction(int transactionId, int accountId, TransactionType type, decimal amount, DateTime date)
        {
            TransactionId = transactionId;
            AccountId = accountId;
            Type = type;
            Amount = amount;
            Date = date;
        }

        public string DisplayTransaction()
        {
            return $"Transaction ID: {TransactionId}, Account ID: {AccountId}, Type: {Type}, Amount: {Amount}, Date: {Date}";
        }
    }
}
