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
        public partial class OperationsForm : Form
        {
            private BankSystem bankSystem;
            private MainMenuForm mainMenu;

            public OperationsForm(BankSystem bankSystem, MainMenuForm mainMenu)
            {
                InitializeComponent();
                this.bankSystem = bankSystem;
                this.mainMenu = mainMenu;
            }

            private void btnGoDeposit_Click(object sender, EventArgs e)
            {
                mainMenu.OpenFormInPanel(new DepositForm(bankSystem, mainMenu));
            }

            private void btnGoWithdraw_Click(object sender, EventArgs e)
            {
                mainMenu.OpenFormInPanel(new WithdrawForm(bankSystem, mainMenu));
            }

            private void btnGoTransfer_Click(object sender, EventArgs e)
            {
                mainMenu.OpenFormInPanel(new TransferForm(bankSystem, mainMenu));
            }
        }
}