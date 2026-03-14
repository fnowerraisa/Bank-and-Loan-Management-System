using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using WindowsFormsApp1;



namespace WindowsFormsApp1
{
    public partial class LoanInfo : Form
    {
        private DataAccess Da { get; set; }
        private DataSet Ds { get; set; }
        private string Sql { get; set; }

        private static string Esc(string s) => (s ?? string.Empty).Replace("'", "''");
        private static string SqlDate(DateTime d) => d.ToString("yyyy-MM-dd");
        private static string SqlDec(decimal d) => d.ToString(CultureInfo.InvariantCulture);

        public LoanInfo()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.dtpLI_End.Format = DateTimePickerFormat.Custom;
            this.dtpLI_End.CustomFormat = "yyyy-MM-dd";
            this.dtpLI_End.ShowCheckBox = true; 
            this.dtpLI_End.Enabled = false;
            this.dtpLI_End.Checked = false;
            this.comboBoxLI_Status.SelectedIndexChanged += comboBoxLI_Status_SelectedIndexChanged;
            PopulateGridView();
            
            this.dgvLoan.CellFormatting += dgvLoan_CellFormatting;
            GenerateLoanID();
            ForNewLoan();
        }
        private void LoanInfo_Load(object sender, EventArgs e)
        {
            PopulateGridView();
           RefreshLoanCounters();
        }
        private void ForNewLoan()
        {
            
            this.lblLIPaid.Visible = false;
            this.txtLIPaid.Visible = false;
            this.txtLIPaid.Text = string.Empty;

            this.txtLI_Amount.Visible = true;
            this.lblLI_Amount.Visible = true;
            this.dtpLI_End.Enabled = false;
            this.dtpLI_End.Checked = false;
        }

        private void ForExistingLoan()
        {
            
            this.lblLIPaid.Visible = true;
            this.txtLIPaid.Visible = true;
            this.txtLI_Amount.Visible = false;
            this.lblLI_Amount.Visible = false;
        }
        private void ClearAll()
        {
            this.txtLI_LID.Clear();
            this.txtLI_LID.ReadOnly = true;
            this.txtLI_CID.Clear();
            this.comboBoxLI_Type.SelectedIndex = -1;
            this.comboBoxLI_Status.SelectedIndex = -1;
            this.txtLI_Amount.Clear();
            this.txtLI_Rate.Clear();
            this.txtLI_Search.Clear();
            this.comboBoxLITex.SelectedIndex = -1;

            this.dtpLI_End.Enabled = false;
            this.dtpLI_End.Checked = false;

            
            PopulateGridView();
            ForNewLoan();
            GenerateLoanID();
        }

        private void GenerateLoanID()
        {
            this.Sql = "select * from Loan order by LoanID desc;";
            DataTable Dt = this.Da.ExecuteQueryTable(this.Sql);
            string LoanID = Dt.Rows[0]["LoanID"].ToString();
            string[] str = LoanID.Split('L');
            int n = Convert.ToInt32(str[1]);
            string newID = "L" + (++n).ToString("d4");
            this.txtLI_LID.Text = newID;
        }
        private void PopulateGridView(string sql = "select * from Loan;")
        {
            this.Ds = this.Da.ExecuteQuery(sql);
            this.dgvLoan.AutoGenerateColumns = false;
            this.dgvLoan.DataSource = this.Ds.Tables[0];
        }
        private void RefreshLoanCounters()
        {
            string sql = @"
                ;WITH L AS (
                    SELECT
                        EndDate     = CAST(EndDate     AS date),
                        AmountLeft  = CAST(AmountLeft  AS decimal(18,2)),
                        LStatus
                    FROM dbo.Loan
                )
                SELECT
                    Overdue = SUM(CASE WHEN AmountLeft > 0 AND EndDate <  CAST(GETDATE() AS date) THEN 1 ELSE 0 END),
                    Due30    = SUM(CASE WHEN AmountLeft > 0 AND DATEDIFF(DAY, CAST(GETDATE() AS date), EndDate) BETWEEN 0 AND 30 THEN 1 ELSE 0 END),
                    Active  = SUM(CASE WHEN LStatus = 'Accepted' THEN 1 ELSE 0 END)
                FROM L;
                ";

            var dt = Da.ExecuteQueryTable(sql);

            int over = dt.Rows[0]["Overdue"] == DBNull.Value ? 0 : Convert.ToInt32(dt.Rows[0]["Overdue"]);
            int due30 = dt.Rows[0]["Due30"] == DBNull.Value ? 0 : Convert.ToInt32(dt.Rows[0]["Due30"]);
            int act = dt.Rows[0]["Active"] == DBNull.Value ? 0 : Convert.ToInt32(dt.Rows[0]["Active"]);

            lblLIOverDue.Text = "  Overdue: "+ over;
            lblLIDueSoon.Text = "  Due ≤ 30 days: "+due30;
            lblLIActive.Text = "  Active: "+act;
        }
        private void btnLIOverDue_Click(object sender, EventArgs e)
        {
            PopulateGridView(@"SELECT * FROM Loan
                       WHERE AmountLeft > 0
                         AND EndDate < CONVERT(date, GETDATE())
                       ORDER BY EndDate ASC;");
        }
        private void dgvLoan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvLoan.Rows[e.RowIndex];
            if (row.Cells["EndDate"].Value == DBNull.Value) return;

            DateTime end = Convert.ToDateTime(row.Cells["EndDate"].Value);
            decimal left = 0;
            if (row.Cells["AmountLeft"].Value != DBNull.Value)
                left = Convert.ToDecimal(row.Cells["AmountLeft"].Value);

            if (left > 0)
            {
                int daysLeft = (end.Date - DateTime.Today).Days;
                if (daysLeft < 0)
                    row.DefaultCellStyle.BackColor = Color.IndianRed;   // overdue
                else if (daysLeft <= 30)
                    row.DefaultCellStyle.BackColor = Color.Gold;        // due soon
                else
                    row.DefaultCellStyle.BackColor = dgvLoan.DefaultCellStyle.BackColor;
            }
        }

        private void btnLI_Back_Click(object sender, EventArgs e)
        {
            AdminPanel AP = new AdminPanel();
            this.Hide();
            AP.Show();
        }

        private void btnLI_Logout_Click(object sender, EventArgs e)
        {
            Login L = new Login();
            this.Hide();
            L.Show();
        }

        private void btnLI_Clear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btnLI_ShowDetails_Click(object sender, EventArgs e)
        {
            PopulateGridView();
            RefreshLoanCounters();
            this.txtLI_Search.Clear();
        }

        private void txtLI_Search_TextChanged(object sender, EventArgs e)
        {
            this.Sql = "SELECT * FROM Loan " +
               "WHERE LoanID LIKE '" + this.txtLI_Search.Text + "%' " +
               "OR CustomerID LIKE '" + this.txtLI_Search.Text + "%';";
            this.PopulateGridView(this.Sql);
        }

        private void btnLI_Save_Click(object sender, EventArgs e)
        {
            
            try
            {
                
                string cid = this.txtLI_CID.Text.Trim();
                this.Sql = "SELECT 1 FROM Customer WHERE CustomerID = '" + Esc(cid) + "';";
                DataTable cust = this.Da.ExecuteQueryTable(this.Sql);
                if (cust.Rows.Count == 0)
                {
                    MessageBox.Show($"Customer "+cid+" does not exist.\nPlease register the customer first.",
                        "Customer Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                
                string loanId = this.txtLI_LID.Text.Trim();
                string loanType = this.comboBoxLI_Type.Text.Trim();
                string status = this.comboBoxLI_Status.Text.Trim();
                string incomeTex = this.comboBoxLITex.Text.Trim();
                bool accepted = status.Equals("Accepted", StringComparison.OrdinalIgnoreCase);

                if (!decimal.TryParse(this.txtLI_Amount.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount) || amount < 0)
                {
                    MessageBox.Show("Enter a valid Amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!decimal.TryParse(this.txtLI_Rate.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal rate) || rate < 0)
                {
                    MessageBox.Show("Enter a valid yearly Interest Rate (e.g., 0.10 for 10%).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime? endDate = null;
                if (accepted)
                {
                    if (!this.dtpLI_End.Checked)
                    {
                        MessageBox.Show("Please select an End Date.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    endDate = this.dtpLI_End.Value.Date;

                    if (!incomeTex.Equals("Valid", StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("IncomeTex must be 'Valid' to accept this loan.", "Blocked",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                
                this.Sql = "SELECT StartDate, EndDate, AmountPayable, AmountLeft, LStatus FROM Loan WHERE LoanID = '" + Esc(loanId) + "';";
                DataTable existDT = this.Da.ExecuteQueryTable(this.Sql);
                bool exists = existDT.Rows.Count == 1;

                DateTime? existingStart = null;
                decimal existingPayable = 0, existingLeft = 0;
                string oldStatus = null;

                if (exists)
                {
                    var r = existDT.Rows[0];
                    oldStatus = r["LStatus"]?.ToString();
                    existingStart = r["StartDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["StartDate"]);
                    existingPayable = r["AmountPayable"] == DBNull.Value ? 0 : Convert.ToDecimal(r["AmountPayable"]);
                    existingLeft = r["AmountLeft"] == DBNull.Value ? 0 : Convert.ToDecimal(r["AmountLeft"]);
                }

                
                DateTime? startForMath = null;
                decimal? amountPayable = null;
                decimal? amountLeft = null;

                if (accepted)
                {
                    
                    if (!exists || !string.Equals(oldStatus, "Accepted", StringComparison.OrdinalIgnoreCase) || existingStart == null)
                        startForMath = DateTime.Today;
                    else
                        startForMath = existingStart.Value.Date;

                    if (endDate <= startForMath)
                    {
                        MessageBox.Show("End Date must be after Start Date.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    double years = (endDate.Value - startForMath.Value).TotalDays / 365.0;
                    amountPayable = amount + (decimal)years * (amount * rate);

                    if (!exists || !string.Equals(oldStatus, "Accepted", StringComparison.OrdinalIgnoreCase) || existingPayable == 0)
                        amountLeft = amountPayable;
                    else
                        amountLeft = existingLeft;
                }

                
                decimal payNow = 0;
                if (exists && !string.IsNullOrWhiteSpace(this.txtLIPaid.Text))
                {
                    if (!decimal.TryParse(this.txtLIPaid.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out payNow) || payNow < 0)
                    {
                        MessageBox.Show("Enter a valid Amount Paid (>= 0).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                if (accepted && amountLeft.HasValue && payNow > 0)
                    amountLeft = Math.Max(0, amountLeft.Value - payNow);

                

                if (exists)
                {
                    if (accepted)
                    {
                        bool setStartNow = (!string.Equals(oldStatus, "Accepted", StringComparison.OrdinalIgnoreCase) || existingStart == null);

                        this.Sql =
                            "UPDATE Loan SET " +
                            "CustomerID = '" + Esc(cid) + "', " +
                            "LoanType = '" + Esc(loanType) + "', " +
                            "LStatus = 'Accepted', " +
                            "Amount = " + SqlDec(amount) + ", " +
                            "InterestRate = " + SqlDec(rate) + ", " +
                            "IncomeTex = '" + Esc(incomeTex) + "', " +
                            (setStartNow ? "StartDate = CONVERT(date, GETDATE()), " : "") +
                            "EndDate = '" + SqlDate(endDate.Value) + "', " +
                            "AmountPayable = " + SqlDec(amountPayable.Value) + ", " +
                            "AmountLeft = " + SqlDec(amountLeft.Value) + " " +
                            "WHERE LoanID = '" + Esc(loanId) + "';";
                    }
                    else
                    {
                        this.Sql =
                            "UPDATE Loan SET " +
                            "CustomerID = '" + Esc(cid) + "', " +
                            "LoanType = '" + Esc(loanType) + "', " +
                            "LStatus = '" + Esc(status) + "', " +
                            "Amount = " + SqlDec(amount) + ", " +
                            "InterestRate = " + SqlDec(rate) + ", " +
                            "IncomeTex = '" + Esc(incomeTex) + "', " +
                            "StartDate = NULL, " +
                            "EndDate = NULL, " +
                            "AmountPayable = NULL, " +
                            "AmountLeft = NULL " +
                            "WHERE LoanID = '" + Esc(loanId) + "';";
                    }

                    int countU = this.Da.ExecuteUpdateQuery(this.Sql);
                    MessageBox.Show(countU == 1 ? (loanId + " has been updated properly") : "Loan data update failed");
                }
                else
                {
                    if (accepted)
                    {
                        this.Sql =
                            "INSERT INTO Loan " +
                            "(LoanID, CustomerID, LoanType, LStatus, Amount, InterestRate, StartDate, EndDate, EmployeeID, AdminID, AmountPayable, AmountLeft, IncomeTex) " +
                            "VALUES (" +
                            "'" + Esc(loanId) + "', " +
                            "'" + Esc(cid) + "', " +
                            "'" + Esc(loanType) + "', " +
                            "'Accepted', " +
                            SqlDec(amount) + ", " +
                            SqlDec(rate) + ", " +
                            "CONVERT(date, GETDATE()), " +
                            "'" + SqlDate(endDate.Value) + "', " +
                            "NULL, 'A001', " +
                            SqlDec(amountPayable.Value) + ", " +
                            SqlDec(amountPayable.Value) + ", " +
                            "'" + Esc(incomeTex) + "'" +
                            ");";
                    }
                    else
                    {
                        this.Sql =
                            "INSERT INTO Loan " +
                            "(LoanID, CustomerID, LoanType, LStatus, Amount, InterestRate, StartDate, EndDate, EmployeeID, AdminID, AmountPayable, AmountLeft, IncomeTex) " +
                            "VALUES (" +
                            "'" + Esc(loanId) + "', " +
                            "'" + Esc(cid) + "', " +
                            "'" + Esc(loanType) + "', " +
                            "'" + Esc(status) + "', " +
                            SqlDec(amount) + ", " +
                            SqlDec(rate) + ", " +
                            "NULL, NULL, NULL, 'A001', NULL, NULL, '" + Esc(incomeTex) + "'" +
                            ");";
                    }

                    int countI = this.Da.ExecuteUpdateQuery(this.Sql);
                    MessageBox.Show(countI == 1 ? (loanId + " has been added properly") : "Loan data insertion failed");
                }

                PopulateGridView();
                RefreshLoanCounters();
                ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured during saving the Loan data\n\n" + exc.Message);
            }
        

        }

        private void btnLI_Delete_Click(object sender, EventArgs e)
        {
          
            try
            {
                if (this.dgvLoan.CurrentRow == null)
                {
                    MessageBox.Show("Please select a loan to delete.");
                    return;
                }

                string loanId = this.dgvLoan.CurrentRow.Cells["LoanID"].Value.ToString();

                this.Sql = "SELECT LStatus, AmountLeft FROM Loan WHERE LoanID = '" + Esc(loanId) + "';";
                DataTable dt = this.Da.ExecuteQueryTable(this.Sql);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Loan not found.");
                    return;
                }

                string status = dt.Rows[0]["LStatus"]?.ToString();
                decimal left = dt.Rows[0]["AmountLeft"] == DBNull.Value ? 0 : Convert.ToDecimal(dt.Rows[0]["AmountLeft"]);

                if (status == "Accepted" && left != 0)
                {
                    MessageBox.Show(
                        "Cannot delete loan.\nAccepted loans can only be deleted if AmountLeft is 0.",
                        "Delete Blocked",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
                else if (status != "Accepted" && status != "Rejected" && status != "Pending")
                {
                    MessageBox.Show(
                        "Cannot delete loan with status " + status,
                        "Delete Blocked",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                if (MessageBox.Show("Delete loan " + loanId + " ?",
                        "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                this.Sql = "DELETE FROM Loan WHERE LoanID = '" + Esc(loanId) + "';";
                int count = this.Da.ExecuteUpdateQuery(this.Sql);
                if (count == 1)
                    MessageBox.Show(loanId + " has been deleted");
                else
                    MessageBox.Show("Loan data deletion failed");

                PopulateGridView();
                RefreshLoanCounters();
                ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured during deletion\n" + exc.Message);
            }
        
        }

        private void dgvLoan_DoubleClick(object sender, EventArgs e)
        {
            if (dgvLoan.CurrentRow == null) return;

            try
            {
                this.txtLI_LID.ReadOnly = true;
                this.txtLI_LID.Text = dgvLoan.CurrentRow.Cells["LoanID"].Value?.ToString();
                this.txtLI_CID.Text = dgvLoan.CurrentRow.Cells["CustomerID"].Value?.ToString();
                this.comboBoxLI_Type.Text = dgvLoan.CurrentRow.Cells["LoanType"].Value?.ToString();
                this.comboBoxLI_Status.Text = dgvLoan.CurrentRow.Cells["LStatus"].Value?.ToString();
                this.txtLI_Amount.Text = dgvLoan.CurrentRow.Cells["Amount"].Value?.ToString();
                this.txtLI_Rate.Text = dgvLoan.CurrentRow.Cells["InterestRate"].Value?.ToString();
                this.comboBoxLITex.Text = dgvLoan.CurrentRow.Cells["IncomeTex"].Value?.ToString();

                var endVal = dgvLoan.CurrentRow.Cells["EndDate"].Value;
                if (endVal == DBNull.Value || endVal == null)
                {
                    this.dtpLI_End.Checked = false;
                }
                else
                {
                    this.dtpLI_End.Value = Convert.ToDateTime(endVal);
                    this.dtpLI_End.Checked = true;
                }

                ForExistingLoan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Loan details: " + ex.Message);
            }
        }

        private void comboBoxLI_Status_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool accepted = this.comboBoxLI_Status.Text.Equals("Accepted", StringComparison.OrdinalIgnoreCase);
            this.dtpLI_End.Enabled = accepted;
            if (!accepted) this.dtpLI_End.Checked = false; 
        }

        private void lblLI_CID_Click(object sender, EventArgs e)
        {

        }

        private void btnLIDueSoon_Click(object sender, EventArgs e)
        {
            PopulateGridView(@"SELECT * FROM Loan
                       WHERE AmountLeft > 0
                         AND DATEDIFF(DAY, CONVERT(date, GETDATE()), EndDate) BETWEEN 0 AND 30
                       ORDER BY EndDate ASC;");
        }

        private void btnLILoans_Click(object sender, EventArgs e)
        {
            PopulateGridView();
        }
    }
    
}
