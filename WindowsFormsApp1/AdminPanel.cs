using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1;



namespace WindowsFormsApp1
{
    public partial class AdminPanel : Form
    {
        public AdminPanel()
        {
            InitializeComponent();
           
        }
      

        private void comboBoxBS_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedItem = comboBoxBS.SelectedItem.ToString();

            if (selectedItem == "Account")
            {
                AccountInfo AI = new AccountInfo();
                this.Hide();
                AI.Show();  
            }
            else if (selectedItem == "Loan")
            {
                LoanInfo LI = new LoanInfo();
                this.Hide();
                LI.Show();  
            }
        }

        private void btnlogout_Click_1(object sender, EventArgs e)
        {
            Login L = new Login();
            this.Hide();
            L.Show();
        }

        private void btnEOV_Click_1(object sender, EventArgs e)
        {
            EmployeeOverView EOV = new EmployeeOverView();
            this.Hide();
            EOV.Show();
        }

        private void btnCOV_Click_1(object sender, EventArgs e)
        {
            CustomerOverView COV = new CustomerOverView();
            this.Hide();
            COV.Show();
        }
    }
}
