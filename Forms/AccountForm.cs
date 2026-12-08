using BankAccountManagementSystem.Enums;
using BankAccountManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
namespace BankAccountManagementSystem.Forms
{
    public partial class AccountForm : Form  
    {
        private BankSystem bankSystem; 

        public AccountForm(BankSystem bankSystem) 
        {

            InitializeComponent();
            this.bankSystem = bankSystem; 

            LoadCustomers(); 
            LoadAccountTypes();

        }

        private void LoadCustomers() 
        {
            cmbCustomers.Items.Clear(); 

            for (int i = 0; i < bankSystem.CustomerCount; i++) 
            {
                cmbCustomers.Items.Add(bankSystem.Customers[i]); 
            }

            cmbCustomers.DisplayMember = "Name"; 
        }

        private void LoadAccountTypes() 
        {
            cmbAccountType.Items.Clear();
            cmbAccountType.Items.Add("Savings"); 
            cmbAccountType.Items.Add("Current"); 
        }

        private void btnFreeze_Click(object sender, EventArgs e)
        {
            if (dgvAccounts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an account.");
                return;
            }

            int accountId = Convert.ToInt32(
                dgvAccounts.SelectedRows[0].Cells["colAccountId"].Value
            );

            bool success = bankSystem.FreezeAccount(accountId);

            if (!success)
            {
                MessageBox.Show("Account not found.");
                return;
            }

            bankSystem.SaveData();

            MessageBox.Show("Account frozen successfully.");

            // تحديث الجدول
            btnShowAccounts_Click(null, null);
        }

        private void btnUnfreeze_Click(object sender, EventArgs e)
        {
            if (dgvAccounts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an account.");
                return;
            }

            int accountId = Convert.ToInt32(
                dgvAccounts.SelectedRows[0].Cells["colAccountId"].Value
            );

            bool success = bankSystem.UnfreezeAccount(accountId);

            if (!success)
            {
                MessageBox.Show("Account not found.");
                return;
            }

            bankSystem.SaveData();

            MessageBox.Show("Account unfrozen successfully.");

            // تحديث الجدول
            btnShowAccounts_Click(null, null);
        }



        private void btnCreateAccount_Click(object sender, EventArgs e) 
        {
            if (cmbCustomers.SelectedItem == null || cmbAccountType.SelectedItem == null || txtBalance.Text.Trim() == "") 
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }


            
            decimal balance;

            if (!decimal.TryParse(txtBalance.Text.Trim(), out balance)) 
            {
                MessageBox.Show("Invalid balance.");
                return;
            }

            Customer selectedCustomer = (Customer)cmbCustomers.SelectedItem; 
            int newAccountId = bankSystem.AccountCount + 1; 

            Account account; 

            if (cmbAccountType.SelectedItem.ToString() == "Savings") 
            {
                account = new SavingsAccount 
                (
                    newAccountId,
                    selectedCustomer.Id,
                    balance,
                    AccountStatus.Active,
                    0.05m
                );
            }
            else
            {
                account = new CurrentAccount
                (
                    newAccountId,
                    selectedCustomer.Id,
                    balance,
                    AccountStatus.Active,
                    1000
                );
            }

            bankSystem.AddAccount(account); 
            bankSystem.SaveData(); 

            MessageBox.Show("Account created successfully.");

            txtBalance.Clear();        
            cmbCustomers.SelectedIndex = -1; 
            cmbAccountType.SelectedIndex = -1;

        }

        private void btnShowAccounts_Click(object sender, EventArgs e) 

        {
                dgvAccounts.Rows.Clear(); 

                for (int i = 0; i < bankSystem.AccountCount; i++) 
                {
                    dgvAccounts.Rows.Add 
                    (
                        bankSystem.Accounts[i].AccountId, 
                        bankSystem.Accounts[i].CustomerId, 
                        bankSystem.Accounts[i].Type, 
                        bankSystem.Accounts[i].Balance, 
                        bankSystem.Accounts[i].Status 
                    );
                }
        }
    }
}