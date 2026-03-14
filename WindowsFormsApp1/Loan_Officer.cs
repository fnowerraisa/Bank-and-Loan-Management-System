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
    public partial class Loan_Officer : Form
    {
        private DataAccess Da { get; set; }
        private DataSet Ds { get; set; }
        private string Sql { get; set; }

        private string employeeID;
        public Loan_Officer(string empID)
        {
            InitializeComponent();
            this.employeeID = empID;
            lblLOWelcome.Text = "Welcome, " + employeeID + " - Loan Officer";
            this.Da = new DataAccess();
            
            PopulateCustomerGrid();
            txtLOViewC_CID.ReadOnly = true;
            PopulateAccountGrid();
            Da.ExecuteUpdateQuery("EXEC sp_ApplySavingsInterest");
            PopulateLoanGrid();
            GenerateCustomerID();
            SetupPanels();
            LO_ForNewLoan();
        }
        public Loan_Officer()
        {
            InitializeComponent();
            this.Da = new DataAccess();          
            PopulateCustomerGrid();
            txtLOViewC_CID.ReadOnly = true;
            PopulateAccountGrid();
            Da.ExecuteUpdateQuery("EXEC sp_ApplySavingsInterest");
            PopulateLoanGrid();
            GenerateCustomerID();
            SetupPanels();
            LO_ForNewLoan();
        }
        private void Loan_Officer_Load(object sender, EventArgs e)
        {
            PopulateLoanGrid();
            RefreshLoanCounters();
        }

        private Panel _currentPanel = null;

        private void SetupPanels()
        {
            
            var rect = panelLO_Customer.Bounds;
            var container = panelLO_Customer.Parent;

            
            panelLO_Account.Parent = container;
            panelLO_Loan.Parent = container;

            panelLO_Account.Bounds = rect;
            panelLO_Loan.Bounds = rect;

            
            panelLO_Customer.Dock = DockStyle.None;
            panelLO_Account.Dock = DockStyle.None;
            panelLO_Loan.Dock = DockStyle.None;

            
            var anchors = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            panelLO_Customer.Anchor = anchors;
            panelLO_Account.Anchor = anchors;
            panelLO_Loan.Anchor = anchors;

            
            panelLO_Customer.Visible = false;
            panelLO_Account.Visible = false;
            panelLO_Loan.Visible = false;
        }

        private void ToggleOnly(Panel target)
        {
            bool willHide = (target == _currentPanel) && target.Visible;

            panelLO_Customer.Visible = false;
            panelLO_Account.Visible = false;
            panelLO_Loan.Visible = false;

            if (!willHide)
            {
                target.Visible = true;
                target.BringToFront();
                _currentPanel = target;
            }
            else
            {
                _currentPanel = null;
            }
        }

        private void GenerateCustomerID()
        {
            this.Sql = "SELECT * FROM Customer ORDER BY CustomerID DESC;";
            DataTable dt = this.Da.ExecuteQueryTable(this.Sql);

            if (dt.Rows.Count > 0)
            {
                string lastId = dt.Rows[0]["CustomerID"].ToString();  
                string[] parts = lastId.Split('C');                   
                int n = Convert.ToInt32(parts[1]);                    
                string newId = "C" + (++n).ToString("D4");            
                this.txtLOViewC_CID.Text = newId;
            }
            else
            {
                
                this.txtLOViewC_CID.Text = "C0001";
            }
        }
        private void GenerateLoanID()
        {
            this.Sql = "select * from Loan order by LoanID desc;";
            DataTable Dt = this.Da.ExecuteQueryTable(this.Sql);
            string LoanID = Dt.Rows[0]["LoanID"].ToString();
            string[] str = LoanID.Split('L');
            int n = Convert.ToInt32(str[1]);
            string newID = "L" + (++n).ToString("d4");
            this.txtML_LID.Text = newID;
        }
        private void ClearAll()
        {
            this.txtML_LID.Clear();
            this.txtML_LID.ReadOnly = true;
            this.txtML_CID.Clear();
            this.comboBoxML_Type.SelectedIndex = -1;
            this.comboBoxML_Status.SelectedIndex = -1;
            this.txtML_Amount.Clear();
            
            this.txtML_Search.Clear();
            

            this.dtpML_End.Enabled = false;
            this.dtpML_End.Checked = false;


            PopulateLoanGrid();
            LO_ForNewLoan();
            GenerateLoanID();
        }

        //Loan policies

        private readonly Dictionary<string, (decimal rate, int years, decimal max)> LoanRules =
            new Dictionary<string, (decimal rate, int years, decimal max)>(StringComparer.OrdinalIgnoreCase)
        {
            { "Student",  (0.05m,  5,  500_000m) },  
            { "Mortgage", (0.105m, 20, 20_000_000m) },
            { "Personal", (0.12m,  3,  1_000_000m) }, 
            { "Vehicle",  (0.11m,  7,  3_000_000m) },
            { "Business", (0.15m,  15, 20_000_000m) },
        };

        private (decimal rate, int years, decimal max) GetLoanDefaults(string loanType)
        {
            return LoanRules.TryGetValue(loanType ?? "", out var r) ? r : (0.05m, 3, 1_000_000m);
        }

        
        private void LO_ForNewLoan()
        {
            
            txtML_Amount.Visible = true;
            lblML_Amount.Visible = true;
            txtML_Paid.Visible = false;
            lblML_Paid.Visible = false;
           
            dtpML_End.Enabled = false;
            dtpML_End.Checked = false;

            txtML_LID.ReadOnly = true;
        }

        private void LO_ForExistingLoan(bool isAccepted)
        {
            
            txtML_Amount.Visible = !isAccepted;
            lblML_Amount.Visible = !isAccepted; 
            txtML_Paid.Visible = isAccepted;
            lblML_Paid.Visible = isAccepted;

            
            dtpML_End.Enabled = false;
        }



        private void PopulateGridView(DataGridView dgv, string sql)
        {
            this.Ds = this.Da.ExecuteQuery(sql);
            dgv.AutoGenerateColumns = false;
            dgv.DataSource = this.Ds.Tables[0];
        }

        private void PopulateCustomerGrid()
        {
            PopulateGridView(dgvLOViewC, "SELECT * FROM Customer;");
        }
        private void PopulateAccountGrid()
        {
            PopulateGridView(dgvLOViewA, "SELECT * FROM Account;");
        }

        private void PopulateLoanGrid()
        {
            PopulateGridView(dgvML_Loan, "SELECT * FROM Loan;");
        }


        private void btnLOLogout_Click(object sender, EventArgs e)
        {
            Login L = new Login();
            this.Hide();
            L.Show();

        }

        // Panel Buttons
        private void btnLOC_Click(object sender, EventArgs e)
        {

            ToggleOnly(panelLO_Customer);
            GenerateCustomerID();
            
        }

        private void btnLO_Accounts_Click(object sender, EventArgs e)
        {
            ToggleOnly(panelLO_Account);
        }

        private void btnLOLoan_Click(object sender, EventArgs e)
        {
            ToggleOnly(panelLO_Loan);
            GenerateLoanID();
            LO_ForNewLoan();
        }

        //Customer
        private void btnLO_ViewC_Save_Click(object sender, EventArgs e)
        {
            
            try
            {
                
                if (string.IsNullOrWhiteSpace(txtLOViewC_CID.Text) ||
                    string.IsNullOrWhiteSpace(txtLOViewC_Name.Text))
                {
                    MessageBox.Show("CustomerID and Name are required.");
                    return;
                }

                
                string id = txtLOViewC_CID.Text.Trim().Replace("'", "''");
                string name = txtLOViewC_Name.Text.Trim().Replace("'", "''");
                string occ = txtLOViewC_Occupation.Text.Trim().Replace("'", "''");
                string inc = txtLOViewC_Income.Text.Trim().Replace(",", "").Replace("'", "''");
                string dob = dtpLOViewC_DOB.Value.ToString("yyyy-MM-dd");
                string ph = txtLOViewC_Contact.Text.Trim().Replace("'", "''");
                string nid = txtLOViewC_NID.Text.Trim().Replace("'", "''");

                
                this.Sql = "SELECT 1 FROM Customer WHERE CustomerID = '" + id + "';";
                this.Ds = this.Da.ExecuteQuery(this.Sql);

                if (this.Ds.Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show("CustomerID already exists. Saving is allowed only for new customers.");
                    return;
                }

                
                this.Sql =
                    "INSERT INTO Customer " +
                    "(CustomerID, CName, Occupation, Income, CDOB, CPhone, NationalID, AdminID) " +
                    "VALUES ('" + id + "', '" + name + "', '" + occ + "', '" + inc + "', '" + dob + "', '" + ph + "', '" + nid + "', 'A001');";

                int count = this.Da.ExecuteUpdateQuery(this.Sql);

                if (count == 1)
                {
                    MessageBox.Show(name + " has been added properly.");
                    PopulateCustomerGrid();
                      
                

                    ClearCustomerInputs();
                }
                else
                {
                    MessageBox.Show("Customer data insertion failed.");
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred while saving the Customer data.\n\n" + exc.Message);
            }
        

        }
        private void ClearCustomerInputs()
        {
            GenerateCustomerID();
            txtLOViewC_Name.Clear();
            txtLOViewC_Occupation.Clear();
            txtLOViewC_Income.Clear();
            this.dtpLOViewC_DOB.Value = DateTime.Today;
            txtLOViewC_Contact.Clear();
            txtLOViewC_NID.Clear();
        }


        private void btnLOViewCDetails_Click(object sender, EventArgs e)
        {           
            PopulateCustomerGrid();
            this.txtLOViewC_Search.Clear();       
        }

        private void txtLOVCSearch_TextChanged(object sender, EventArgs e)
        {
            this.Sql = "SELECT * FROM Customer " +
               "WHERE CustomerID LIKE '" + this.txtLOViewC_Search.Text + "%' " +
               "OR CName LIKE '" + this.txtLOViewC_Search.Text + "%';";
            PopulateGridView(dgvLOViewC, this.Sql);
        }

        //Account
        private void txttLOViewA_Search_TextChanged(object sender, EventArgs e)
        {
            this.Sql = "SELECT * FROM Account " +
               "WHERE AccountID LIKE '" + this.txttLOViewA_Search.Text + "%' " +
               "OR CustomerID LIKE '" + this.txttLOViewA_Search.Text + "%';";
            PopulateGridView(dgvLOViewA, this.Sql);
        }

        private void btnLOViewA_Details_Click(object sender, EventArgs e)
        {
            PopulateAccountGrid();
            this.txttLOViewA_Search.Clear();
        }

        //Loan

        private void txtML_Search_TextChanged(object sender, EventArgs e)
        {
            this.Sql = "SELECT * FROM Loan " +
               "WHERE LoanID LIKE '" + this.txtML_Search.Text + "%' " +
               "OR CustomerID LIKE '" + this.txtML_Search.Text + "%';";
            this.PopulateGridView(dgvML_Loan,this.Sql);
        }

        private void btnML_ShowDetails_Click(object sender, EventArgs e)
        {
            PopulateLoanGrid();
            RefreshLoanCounters();
            this.txtML_Search.Clear();
        }

        private void dgvML_Loan_DoubleClick(object sender, EventArgs e)
        {

            if (dgvML_Loan.CurrentRow == null) return;

            try
            {
                txtML_LID.ReadOnly = true;
                txtML_LID.Text = dgvML_Loan.CurrentRow.Cells["LoanID"].Value?.ToString();
                txtML_CID.Text = dgvML_Loan.CurrentRow.Cells["MLCustomerID"].Value?.ToString();
                comboBoxML_Type.Text = dgvML_Loan.CurrentRow.Cells["LoanType"].Value?.ToString();

                var status = dgvML_Loan.CurrentRow.Cells["LStatus"].Value?.ToString();
                comboBoxML_Status.Text = status;

                txtML_Amount.Text = dgvML_Loan.CurrentRow.Cells["Amount"].Value?.ToString();
                txtML_Paid.Text = string.Empty; 

                var endVal = dgvML_Loan.CurrentRow.Cells["EndDate"].Value;
                if (endVal == DBNull.Value || endVal == null)
                {
                    dtpML_End.Checked = false;
                }
                else
                {
                    dtpML_End.Value = Convert.ToDateTime(endVal);
                    dtpML_End.Checked = true;
                }

                LO_ForExistingLoan(isAccepted: string.Equals(status, "Accepted", StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Loan details: " + ex.Message);
            }
        }

        private static string Esc(string s) => (s ?? string.Empty).Replace("'", "''");
        private static string SqlDate(DateTime d) => d.ToString("yyyy-MM-dd");
        private static string SqlDec(decimal d) => d.ToString(System.Globalization.CultureInfo.InvariantCulture);

        private void btnML_Save_Click(object sender, EventArgs e)
        {
            
            try
            {
                string loanId = txtML_LID.Text.Trim();
                string cid = txtML_CID.Text.Trim();
                string loanType = comboBoxML_Type.Text.Trim();
                string status = comboBoxML_Status.Text.Trim();   

                if (string.IsNullOrWhiteSpace(cid) || string.IsNullOrWhiteSpace(loanType) || string.IsNullOrWhiteSpace(status))
                {
                    MessageBox.Show("Customer ID, Loan Type, and Status are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                
                this.Sql = "SELECT 1 FROM Customer WHERE CustomerID = '" + Esc(cid) + "';";
                DataTable cust = this.Da.ExecuteQueryTable(this.Sql);
                if (cust.Rows.Count == 0)
                {
                    MessageBox.Show("Customer " + cid + " does not exist. Please register the customer first.", "Customer Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                
                var (rate, years, maxAmount) = GetLoanDefaults(loanType);

                
                this.Sql = "SELECT LStatus, Amount, AmountPayable, AmountLeft, StartDate, EndDate, InterestRate, IncomeTex " +
                           "FROM Loan WHERE LoanID = '" + Esc(loanId) + "';";
                DataTable dtExist = this.Da.ExecuteQueryTable(this.Sql);
                bool exists = dtExist.Rows.Count == 1;

                string incomeTex = exists ? (dtExist.Rows[0]["IncomeTex"]?.ToString() ?? "Under Verification") : "Under Verification";
                bool incomeValid = string.Equals(incomeTex, "Valid", StringComparison.OrdinalIgnoreCase);

                
                decimal amount = 0m;
                if (!exists)
                {
                    if (!decimal.TryParse(txtML_Amount.Text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out amount) || amount <= 0)
                    {
                        MessageBox.Show("Enter a valid Amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (amount > maxAmount)
                    {
                        MessageBox.Show("Amount exceeds the limit for " + loanType + ". Please contact the Admin.", "Limit Exceeded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    
                    if (string.Equals(status, "Accepted", StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("IncomeTex needs Admin verification before acceptance. Current state: Under Verification.", "Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    
                    this.Sql =
                        "INSERT INTO Loan " +
                        "(LoanID, CustomerID, LoanType, LStatus, Amount, InterestRate, StartDate, EndDate, EmployeeID, AdminID, AmountPayable, AmountLeft, IncomeTex) " +
                        "VALUES (" +
                        "'" + Esc(loanId) + "', " +
                        "'" + Esc(cid) + "', " +
                        "'" + Esc(loanType) + "', " +
                        "'" + Esc(status) + "', " +
                        SqlDec(amount) + ", " +
                        "NULL, NULL, NULL, " +
                        "'" + Esc(this.employeeID ?? string.Empty) + "', " +
                        "NULL, NULL, NULL, 'Under Verification');";

                    int ins = this.Da.ExecuteUpdateQuery(this.Sql);
                    MessageBox.Show(ins == 1 ? (loanId + " created as " + status + ". Awaiting Admin IncomeTex verification.") : "Insert failed.");

                    PopulateLoanGrid();
                    RefreshLoanCounters();
                    GenerateLoanID(); LO_ForNewLoan();
                    return;
                }

                // EXISTING loan
                var r = dtExist.Rows[0];
                string oldStatus = r["LStatus"]?.ToString();
                bool alreadyAccepted = string.Equals(oldStatus, "Accepted", StringComparison.OrdinalIgnoreCase);

                if (alreadyAccepted)
                {
                    
                    decimal pay = 0m;
                    if (string.IsNullOrWhiteSpace(txtML_Paid.Text) ||
                        !decimal.TryParse(txtML_Paid.Text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out pay) ||
                        pay < 0)
                    {
                        MessageBox.Show("Enter a valid Amount Paid (>= 0).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    decimal left = r["AmountLeft"] == DBNull.Value ? 0 : Convert.ToDecimal(r["AmountLeft"]);
                    decimal newLeft = Math.Max(0, left - pay);

                    this.Sql = "UPDATE Loan SET AmountLeft = " + SqlDec(newLeft) + " WHERE LoanID = '" + Esc(loanId) + "';";
                    int upd = this.Da.ExecuteUpdateQuery(this.Sql);
                    MessageBox.Show(upd == 1 ? ("Payment recorded. Amount Left: " + newLeft) : "Payment update failed.");

                    PopulateLoanGrid();
                    return;
                }

                decimal newAmount = r["Amount"] == DBNull.Value ? 0 : Convert.ToDecimal(r["Amount"]);
                if (!string.IsNullOrWhiteSpace(txtML_Amount.Text))
                {
                    if (!decimal.TryParse(txtML_Amount.Text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out newAmount) || newAmount <= 0)
                    {
                        MessageBox.Show("Enter a valid Amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (newAmount > maxAmount)
                    {
                        MessageBox.Show("Amount exceeds the limit for " + loanType + ". Please contact the Admin.", "Limit Exceeded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

               
                if (string.Equals(status, "Accepted", StringComparison.OrdinalIgnoreCase))
                {
                    if (!incomeValid)
                    {
                        MessageBox.Show("Loan cannot be Accepted: IncomeTex is not 'Valid' (current: " + (incomeTex ?? "Under Verification") + "). Please contact Admin.", "Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    
                    DateTime start = DateTime.Today;
                    DateTime end = start.AddYears(years);
                    decimal amountPayable = newAmount + (newAmount * rate * years); 
                    decimal amountLeft = amountPayable;

                    this.Sql =
                        "UPDATE Loan SET " +
                        "CustomerID = '" + Esc(cid) + "', " +
                        "LoanType   = '" + Esc(loanType) + "', " +
                        "LStatus    = 'Accepted', " +
                        "Amount     = " + SqlDec(newAmount) + ", " +
                        "InterestRate = " + SqlDec(rate) + ", " +
                        "StartDate    = '" + SqlDate(start) + "', " +
                        "EndDate      = '" + SqlDate(end) + "', " +
                        "AmountPayable = " + SqlDec(amountPayable) + ", " +
                        "AmountLeft    = " + SqlDec(amountLeft) + " " +
                        "WHERE LoanID = '" + Esc(loanId) + "';";

                    int upd = this.Da.ExecuteUpdateQuery(this.Sql);
                    MessageBox.Show(upd == 1 ? (loanId + " has been Accepted.") : "Accept failed.");
                }
                else
                {
                    
                    this.Sql =
                        "UPDATE Loan SET " +
                        "CustomerID = '" + Esc(cid) + "', " +
                        "LoanType   = '" + Esc(loanType) + "', " +
                        "LStatus    = '" + Esc(status) + "', " +
                        "Amount     = " + SqlDec(newAmount) + ", " +
                        "InterestRate = NULL, " +
                        "StartDate    = NULL, " +
                        "EndDate      = NULL, " +
                        "AmountPayable = NULL, " +
                        "AmountLeft    = NULL " +
                        "WHERE LoanID = '" + Esc(loanId) + "';";

                    int upd = this.Da.ExecuteUpdateQuery(this.Sql);
                    MessageBox.Show(upd == 1 ? (loanId + " updated as " + status + ".") : "Update failed.");
                }

                PopulateLoanGrid();
                RefreshLoanCounters();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error occurred while saving the Loan.\n\n" + exc.Message);
            }
        }

        private void btnML_Clear_Click(object sender, EventArgs e)
        {
            ClearAll();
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

            lblLOOverDue.Text = $"Overdue: {over}";
            lblLODueSoon.Text = $"Due ≤ 30 days: {due30}";
            lblLOActive.Text = $"Active: {act}";
        }
        private void btnLOOverDue_Click(object sender, EventArgs e)
        {
            this.Sql = (@"SELECT * FROM Loan
                       WHERE AmountLeft > 0
                         AND EndDate < CONVERT(date, GETDATE())
                       ORDER BY EndDate ASC;");
            this.PopulateGridView(dgvML_Loan, this.Sql);
        }
        private void btnLODueSoon_Click(object sender, EventArgs e)
        {
            this.Sql = (@"SELECT * FROM Loan
                       WHERE AmountLeft > 0
                         AND DATEDIFF(DAY, CONVERT(date, GETDATE()), EndDate) BETWEEN 0 AND 30
                       ORDER BY EndDate ASC;");
            this.PopulateGridView(dgvML_Loan, this.Sql);
        }

        private void btnLOLoans_Click(object sender, EventArgs e)
        {
            PopulateLoanGrid();
        }
        private void dgvML_Loan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvML_Loan.Rows[e.RowIndex];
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
                    row.DefaultCellStyle.BackColor = dgvML_Loan.DefaultCellStyle.BackColor;
            }
        }

        private void panelLO_Loan_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}


