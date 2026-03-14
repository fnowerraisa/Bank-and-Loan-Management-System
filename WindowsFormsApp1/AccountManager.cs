using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class AccountManager : Form
    {
        private DataAccess Da { get; set; }
        private DataSet Ds { get; set; }
        private string Sql { get; set; }

        private string employeeID;
        public AccountManager(string empID)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            Da.ExecuteUpdateQuery("EXEC sp_ApplySavingsInterest");
            PopulateGridView();
            GenerateAccountID();
            this.employeeID = empID;
            lblAMWelcome.Text = "Welcome, " + employeeID + " - Account Manager";
        }
        private void PopulateGridView(string sql = "SELECT * FROM Account;")
        {
            this.Ds = this.Da.ExecuteQuery(sql);
            this.dgvAM_Account.AutoGenerateColumns = false;
            this.dgvAM_Account.DataSource = this.Ds.Tables[0];

            this.dgvAM_Account.MultiSelect = false;
            this.dgvAM_Account.AllowUserToAddRows = false;
            this.dgvAM_Account.ReadOnly = true;

            this.dgvAM_Account.ColumnHeadersVisible = true;

            this.dgvAM_Account.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAM_Account.RowHeadersDefaultCellStyle.BackColor = Color.White;

            this.dgvAM_Account.DefaultCellStyle.SelectionBackColor = Color.DarkGreen;
            this.dgvAM_Account.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        private string GenerateAccountID()
        {
            this.Sql = "SELECT * FROM Account ORDER BY AccountID DESC;";
            DataTable Dt = this.Da.ExecuteQueryTable(this.Sql);
            string newAccountID;

            if (Dt.Rows.Count > 0)
            {
                string AccountID = Dt.Rows[0]["AccountID"].ToString();
                string[] str = AccountID.Split(new[] { "AC" }, StringSplitOptions.None);
                int n = Convert.ToInt32(str[1]);
                newAccountID = "AC" + (++n).ToString("D4");
            }
            else
            {
                newAccountID = "AC0001";
            }

            this.txtAM_Account_ID.Text = newAccountID;
            return newAccountID;
        }

        private void ClearAll()
        {
            this.txtAM_Account_ID.Clear();
            this.txtAM_Customer_ID.Clear();
            this.cmbAM_Type.SelectedIndex = -1;
            this.txtAM_Balance.Clear();
            this.txtAM_OpenDate.Clear();
            this.cmbAM_Status.SelectedIndex = -1;
            this.txtAM_Search.Clear();

            this.txtAM_Account_ID.ReadOnly = false;
            this.txtAM_Customer_ID.ReadOnly = false;

            GenerateAccountID();
            //this.txtAM_Customer_ID.Focus();
        }

        private void btnAM_Search_Click(object sender, EventArgs e)
        {
            string searchText = this.txtAM_Search.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(searchText))
            {
                PopulateGridView();
                return;
            }

            string sqlQuery = "";

            if (string.Equals(searchText, "active", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(searchText, "closed", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(searchText, "inactive", StringComparison.OrdinalIgnoreCase))
            {
                sqlQuery = "SELECT * FROM Account WHERE UPPER(AStatus) LIKE UPPER('%" + searchText + "%')";
            }
            else if (string.Equals(searchText, "saving", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(searchText, "current", StringComparison.OrdinalIgnoreCase))
            {
                sqlQuery = "SELECT * FROM Account WHERE UPPER(AccountType) LIKE UPPER('%" + searchText + "%')";
            }
            else
            {
                sqlQuery = "SELECT * FROM Account WHERE UPPER(AccountID) LIKE UPPER('%" + searchText + "%') " +
                           "OR UPPER(CustomerID) LIKE UPPER('%" + searchText + "%')";
            }

            DataTable dt = this.Da.ExecuteQueryTable(sqlQuery);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No Data Exist!");
                this.dgvAM_Account.DataSource = null;
            }

            this.Sql = sqlQuery;
            PopulateGridView(this.Sql);
        }

        private void btnAM_Generate_Click(object sender, EventArgs e)
        {
            try
            {
                string customerId = txtAM_Customer_ID.Text.Trim();

                if (string.IsNullOrEmpty(customerId))
                {
                    MessageBox.Show("Please enter a Customer ID first.");
                    return;
                }

                string checkSql = "SELECT * FROM Customer WHERE CustomerID = '" + customerId + "';";
                DataTable custDt = this.Da.ExecuteQueryTable(checkSql);
                if (custDt.Rows.Count == 0)
                {
                    MessageBox.Show("CustomerID does not exist. Please register customer first.");
                    return;
                }

                

                string newAccountID = GenerateAccountID();

                string accountType = this.cmbAM_Type.Text.Trim().Replace("'", "''");   
                string status = "Active";                                         

                string insertSql = @"
                    INSERT INTO Account
                        (AccountID, CustomerID, AccountType, Balance, AStatus, EmployeeID, AdminID, LastInterestApplied)
                    VALUES
                        ('" + newAccountID.Replace("'", "''") + @"',
                         '" + customerId.Replace("'", "''") + @"',
                         '" + accountType + @"',
                          0,
                         '" + status + @"',
                         '" + this.employeeID.Replace("'", "''") + @"',
                          NULL,
                          GETDATE());";   

                int count = this.Da.ExecuteUpdateQuery(insertSql);

                if (count == 1)
                {
                    MessageBox.Show("Account " + newAccountID + " created successfully for Customer " + customerId);
                }
                else
                {
                    MessageBox.Show("Failed to create account.");
                }

                this.PopulateGridView();
                this.txtAM_Account_ID.ReadOnly = true;
                this.txtAM_Customer_ID.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating account: " + ex.Message);
            }
        }

        private void btnAM_Clear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void dgvAM_Account_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            {
                try
                {
                    this.txtAM_Account_ID.ReadOnly = true;
                    this.txtAM_Customer_ID.ReadOnly = true;

                    this.txtAM_Account_ID.Text = dgvAM_Account.Rows[e.RowIndex].Cells["AccountID"].Value?.ToString();
                    this.txtAM_Customer_ID.Text = dgvAM_Account.Rows[e.RowIndex].Cells["CustomerID"].Value?.ToString();
                    this.cmbAM_Type.Text = dgvAM_Account.Rows[e.RowIndex].Cells["AccountType"].Value?.ToString();
                    this.txtAM_Balance.Text = dgvAM_Account.Rows[e.RowIndex].Cells["Balance"].Value?.ToString();
                    this.cmbAM_Status.Text = dgvAM_Account.Rows[e.RowIndex].Cells["AStatus"].Value?.ToString();
                    this.txtAM_OpenDate.Text = dgvAM_Account.Rows[e.RowIndex].Cells["OpenDate"].Value?.ToString();

                    if (e.ColumnIndex == -1) 
                    {
                        dgvAM_Account.Rows[e.RowIndex].Selected = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading Account details: " + ex.Message);
                }
            }
        }


        

        private void btnAM_LogOut_Click(object sender, EventArgs e)
        {
            Login L = new Login();
            this.Hide();
            L.Show();
        }

        private void btnAM_Transaction_Click(object sender, EventArgs e)
        {
            panel_AM_Transaction.Visible = !panel_AM_Transaction.Visible;
        }

        private void btnAM_Deposit_Click(object sender, EventArgs e)
        {
            try
            {
                string accNo = txtAM_AccNo_Deposit.Text.Trim();

                if (string.IsNullOrEmpty(accNo) ||
                    !int.TryParse(txtAM_Deposit_Amount.Text.Trim(), out int depositAmount) ||
                    depositAmount <= 0)
                {
                    MessageBox.Show("Please enter a valid Account ID and a positive amount.");
                    return;
                }

                string checkSql = "SELECT Balance FROM Account WHERE AccountID = '" + accNo + "';";
                DataTable dt = this.Da.ExecuteQueryTable(checkSql);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Account not found.");
                    return;
                }

                int currentBalance = Convert.ToInt32(dt.Rows[0]["Balance"]);
                int newBalance = currentBalance + depositAmount;
                string updateSql = "UPDATE Account SET Balance = " + newBalance + " WHERE AccountID = '" + accNo + "';";
                int count = this.Da.ExecuteUpdateQuery(updateSql);

                if (count == 1)
                {
                    MessageBox.Show("Deposit successful. New Balance: " + newBalance);
                    this.PopulateGridView();
                }
                else
                {
                    MessageBox.Show("Failed to update balance.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error depositing: " + ex.Message);
            }
            finally
            {
                txtAM_AccNo_Deposit.Clear();
                txtAM_Deposit_Amount.Clear();
            }
        }

        private void btnAM_Withdraw_Click(object sender, EventArgs e)
        {
            try
            {
                string accNo = txtAM_AccNo_Withdraw.Text.Trim();

                if (string.IsNullOrEmpty(accNo) ||
                    !int.TryParse(txtAM_Withdraw_Amount.Text.Trim(), out int withdrawAmount) ||
                    withdrawAmount <= 0)
                {
                    MessageBox.Show("Please enter a valid Account ID and a positive amount.");
                    return;
                }

                string checkSql = "SELECT Balance FROM Account WHERE AccountID = '" + accNo + "';";
                DataTable dt = this.Da.ExecuteQueryTable(checkSql);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Account not found.");
                    return;
                }

                int currentBalance = Convert.ToInt32(dt.Rows[0]["Balance"]);

                if (currentBalance < withdrawAmount)
                {
                    MessageBox.Show("Insufficient funds!!!.");
                    return;
                }

                int newBalance = currentBalance - withdrawAmount;
                string updateSql = "UPDATE Account SET Balance = " + newBalance + " WHERE AccountID = '" + accNo + "';";
                int count = this.Da.ExecuteUpdateQuery(updateSql);

                if (count == 1)
                {
                    MessageBox.Show("Withdrawal successful. New Balance: " + newBalance);
                    this.PopulateGridView();
                }
                else
                {
                    MessageBox.Show("Failed to update balance.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error withdrawing: " + ex.Message);
            }
            finally
            {
                txtAM_AccNo_Withdraw.Clear();
                txtAM_Withdraw_Amount.Clear();
            }
        }

        private void btnAM_Save_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime parsedDate;
                if (!DateTime.TryParseExact(txtAM_OpenDate.Text,
                                            "dd-MM-yyyy",
                                            System.Globalization.CultureInfo.InvariantCulture,
                                            System.Globalization.DateTimeStyles.None,
                                            out parsedDate))
                {
                    MessageBox.Show("Invalid date format. Please enter date as dd-MM-yyyy (e.g., 17-09-2025).");
                    return;
                }

                string safeDate = parsedDate.ToString("dd-MM-yyyy");

                this.Sql = @"UPDATE Account
                SET AccountType = '" + this.cmbAM_Type.Text + @"',
                    AStatus     = '" + this.cmbAM_Status.Text + @"',
                    OpenDate    = '" + safeDate + @"'
                WHERE AccountID = '" + this.txtAM_Account_ID.Text + "';";

                int count = this.Da.ExecuteUpdateQuery(this.Sql);
                if (count == 1)
                {
                    MessageBox.Show(this.txtAM_Account_ID.Text + " has been updated properly");
                }
                else
                {
                    MessageBox.Show("No account found with ID " + this.txtAM_Account_ID.Text);
                }

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred while saving the account\n\n" + exc.Message);
            }
        }

        private void panelAccountManager_Paint(object sender, PaintEventArgs e)
        {
        }

        private void AccountManager_Load(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        
       
    }
}
