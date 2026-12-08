using BankAccountManagementSystem.Enums;
using BankAccountManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankAccountManagementSystem.Forms
{
    public partial class TransactionForm : Form
    {
        private BankSystem bankSystem;


        // Display transactions in the DataGridView with optional filters for account ID and transaction type ( AI generated code )

        private void DisplayTransactions(int accountIdFilter = -1, string typeFilter = "All")
        {
            dgvTransactions.Rows.Clear();

            for (int i = 0; i < bankSystem.TransactionCount; i++)
            {
                Transaction transaction = bankSystem.Transactions[i];

                bool matchAccount = accountIdFilter == -1 || transaction.AccountId == accountIdFilter;
                bool matchType = typeFilter == "All" || transaction.Type.ToString() == typeFilter;

                if (!matchAccount || !matchType)
                    continue;

                int rowIndex = dgvTransactions.Rows.Add
                    (
                        transaction.TransactionId,
                        transaction.AccountId,
                        transaction.Type,
                        transaction.Amount,
                        transaction.Date
                    );


                // Set row color based on transaction type

                DataGridViewRow row = dgvTransactions.Rows[rowIndex]; 

                if (transaction.Type == TransactionType.Deposit)
                    {
                        row.DefaultCellStyle.ForeColor = Color.Green;
                    }
                    else if (transaction.Type == TransactionType.Withdraw)
                    {
                        row.DefaultCellStyle.ForeColor = Color.Red;
                    }
                    else if (transaction.Type == TransactionType.Transfer)
                    {
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(0, 122, 204);
                    }
            }
         }
        


        // Search transactions based on account ID and transaction type ( AI generated code )

        private void btnSearchTransactions_Click(object sender, EventArgs e)
        {
            int accountId = -1;

            if (txtSearchAccountId.Text.Trim() != "")
            {
                if (!int.TryParse(txtSearchAccountId.Text.Trim(), out accountId))
                {
                    MessageBox.Show("Invalid Account ID.");
                    return;
                }
            }

            string selectedType = cmbTransactionType.SelectedItem.ToString();

            DisplayTransactions(accountId, selectedType);
        }

        // Clear filters and display all transactions ( AI generated code )
        private void btnShowTransactions_Click(object sender, EventArgs e)
        {
            DisplayTransactions();
        }


        // Clear filters and display all transactions ( AI generated code )
        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            txtSearchAccountId.Clear();
            cmbTransactionType.SelectedIndex = 0;

            DisplayTransactions();
        }



        public TransactionForm(BankSystem bankSystem)
        {
            InitializeComponent();
            this.bankSystem = bankSystem;

            cmbTransactionType.Items.Clear();
            cmbTransactionType.Items.Add("All");
            cmbTransactionType.Items.Add("Deposit");
            cmbTransactionType.Items.Add("Withdraw");
            cmbTransactionType.Items.Add("Transfer");
            cmbTransactionType.SelectedIndex = 0;



            // hover effect for the buttons ( AI generated code )

            btnSearchTransactions.MouseEnter += (s, e) =>
            {
                btnSearchTransactions.BackColor = Color.FromArgb(0, 100, 180);
            };

            btnSearchTransactions.MouseLeave += (s, e) =>
            {
                btnSearchTransactions.BackColor = Color.FromArgb(0, 140, 0);
            };



            btnShowTransaction.MouseEnter += (s, e) =>
            {
                btnShowTransaction.BackColor = Color.FromArgb(0, 100, 180);
            };

            btnShowTransaction.MouseLeave += (s, e) =>
            {
                btnShowTransaction.BackColor = Color.FromArgb(0, 122, 204);
            };



            btnClearFilter.MouseEnter += (s, e) =>
            {
                btnClearFilter.BackColor = Color.FromArgb(90, 90, 90);
            };

            btnClearFilter.MouseLeave += (s, e) =>
            {
                btnClearFilter.BackColor = Color.FromArgb(120, 120, 120);
            };
        }
    }
}