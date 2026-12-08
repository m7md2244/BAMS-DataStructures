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
    public partial class MainMenuForm : Form
    {
        private BankSystem bankSystem;   

        public MainMenuForm()
        {
            InitializeComponent();

            bankSystem = new BankSystem();
            bankSystem.LoadData();
            SetActiveButton(btnMainMenuSide);
        }

         public void OpenFormInPanel(Form form)   
        {
            pnlMain.Controls.Clear();

            form.TopLevel = false;

            pnlMain.Controls.Add(form);
            form.Show();
        }
       

        private void SetActiveButton(Button activeBtn)
        {
            foreach (Control ctrl in pnlSideBar.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.BackColor = Color.FromArgb(10, 35, 80);
                    btn.ForeColor = Color.White;
                    btnExitSide.BackColor = Color.Red;
                }
            }

            activeBtn.BackColor = Color.FromArgb(0, 122, 204);
        }

        private void btnMainMenuSide_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnMainMenuSide);
            pnlMain.Controls.Clear();


            pnlMain.Controls.Add(lblSub);
            pnlMain.Controls.Add(lblMainMenu);
            pnlMain.Controls.Add(lblMainMenuSub);

        }

        private void btnAccountsSide_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnAccountsSide);
            OpenFormInPanel(new AccountForm(bankSystem));
        }

        private void btnCustomersSide_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnCustomersSide);
            OpenFormInPanel(new CustomerForm(bankSystem));
        }

        private void btnTransactionsSide_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnTransactionsSide);
            OpenFormInPanel(new TransactionForm(bankSystem));
        }

        private void btnExitSide_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnOperations_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnOperationsSide);
            OpenFormInPanel(new OperationsForm(bankSystem, this));
        }
    }
}