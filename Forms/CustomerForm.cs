using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BankAccountManagementSystem.Models;

namespace BankAccountManagementSystem.Forms
{
    public partial class CustomerForm : Form 
    {
        private BankSystem bankSystem; 
         
        public CustomerForm(BankSystem bankSystem) 
        {
            InitializeComponent();
            this.bankSystem = bankSystem; 


            // Hover effect for buttons ( AI used )

            btnAddCustomer.MouseEnter += (s, e) =>
            {
                btnAddCustomer.BackColor = Color.FromArgb(0, 100, 180);
            };

            btnAddCustomer.MouseLeave += (s, e) =>
            {
                btnAddCustomer.BackColor = Color.FromArgb(0, 140, 0);
            };

            btnShowCustomers.MouseEnter += (s, e) =>
            {
                btnShowCustomers.BackColor = Color.FromArgb(0, 100, 180);
            };

            btnShowCustomers.MouseLeave += (s, e) =>
            {
                btnShowCustomers.BackColor = Color.FromArgb(0, 122, 204);
            };
        }

        private void btnAddCustomer_Click(object sender, EventArgs e) 
        {
            if (txtName.Text.Trim() == "" || txtPhone.Text.Trim() == "")  
            {
                MessageBox.Show("Please enter name and phone.");
                return;
            }

            int newId = bankSystem.CustomerCount + 1; 

            Customer customer = new Customer(newId, txtName.Text.Trim(), txtPhone.Text.Trim()); 

            bankSystem.AddCustomer(customer);
            bankSystem.SaveData(); 

            MessageBox.Show("Customer added successfully.");

            txtName.Clear(); 
            txtPhone.Clear(); 
        }
        
       
        private void btnShowCustomers_Click(object sender, EventArgs e)
        {
            dgvCustomers.Rows.Clear();

            for (int i = 0; i < bankSystem.CustomerCount; i++)
            {
                dgvCustomers.Rows.Add(
                    bankSystem.Customers[i].Id,
                    bankSystem.Customers[i].Name,
                    bankSystem.Customers[i].Phone
                );
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
