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
    public partial class EmployeeOverView : Form
    {
        private DataAccess Da { get; set; }
        private DataSet Ds { get; set; }
        private string Sql { get; set; }
        public EmployeeOverView()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            PopulateGridView();
            GenerateEmployeeID();
        }
        private void ClearAll()
        {
            this.txtEOV_EID.Clear();
            this.txtEOV_EID.ReadOnly = true;
            this.txtEOV_EN.Clear();
            this.txtEOV_EE.Clear();
            this.txtEOV_Salary.Clear();
            this.comboBoxER.SelectedIndex = -1;
            this.txtEOV_ES.Clear();
            GenerateEmployeeID();
        }

        private void GenerateEmployeeID()
        {
            this.Sql = "select * from Employee order by EmployeeID desc;";
            DataTable Dt = this.Da.ExecuteQueryTable(this.Sql);
            string EmployeeID = Dt.Rows[0]["EmployeeID"].ToString();
            string[] str = EmployeeID.Split('E');
            int n = Convert.ToInt32(str[1]);
            string newID = "E" + (++n).ToString("d3");
            this.txtEOV_EID.Text = newID;
        }
        private void PopulateGridView(string sql = "select * from Employee;")
        {
            this.Ds = this.Da.ExecuteQuery(sql);
            this.dgvEmployee.AutoGenerateColumns = false;
            this.dgvEmployee.DataSource = this.Ds.Tables[0];
        }

        private void btnEOV_C_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        

        private void btnEOV_S_Click_1(object sender, EventArgs e)
        {
            try
            {
                this.Sql = "select * from Employee where EmployeeID = '" + this.txtEOV_EID.Text + "';";
                this.Ds = this.Da.ExecuteQuery(this.Sql);
                if (this.Ds.Tables[0].Rows.Count == 1)
                {
                    this.Sql = @"update Employee
                    set EName = '" + this.txtEOV_EN.Text + @"',                  
                    EEmail = '" + this.txtEOV_EE.Text + @"',
                    Role = '" + this.comboBoxER.Text + @"',
                    Salary = '"+ this.txtEOV_Salary.Text+ @"'
                    where EmployeeID = '" + this.txtEOV_EID.Text + "';";
                    int count = this.Da.ExecuteUpdateQuery(this.Sql);
                    if (count == 1)
                    {
                        MessageBox.Show(this.txtEOV_EN.Text + " has been updated properly");
                    }
                    else
                    {
                        MessageBox.Show("Employee data updation failed");
                    }
                }
                else
                {
                    if (!decimal.TryParse(txtEOV_Salary.Text.Trim(), out var salary) || salary < 0)
                    {
                        MessageBox.Show("Enter a valid non-negative salary.");
                        return;
                    }

                    this.Sql = @"INSERT INTO Employee (EmployeeID, EName, EPassword, EEmail, Role, AdminID, WSDate, Salary)
                    VALUES ('" + this.txtEOV_EID.Text + "', '" + this.txtEOV_EN.Text + "', '123', '" + this.txtEOV_EE.Text + "', '" + this.comboBoxER.Text + "', 'A001', GETDATE(),'" + this.txtEOV_Salary.Text.Trim() + "');";

                    int count = this.Da.ExecuteUpdateQuery(this.Sql);
                    if (count == 1)
                    {
                        MessageBox.Show(this.txtEOV_EN.Text + " has been added properly");
                    }
                    else
                    {
                        MessageBox.Show("Employee data insertion failed");
                    }
                }
                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured during saving the Employee data\n\n" + exc.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AdminPanel AP = new AdminPanel();
            this.Hide();
            AP.Show();
        }

        private void btneovlogout_Click(object sender, EventArgs e)
        {
            Login L = new Login();
            this.Hide();
            L.Show();
        }

        private void dgvEmployee_DoubleClick(object sender, EventArgs e)
        {
            if (dgvEmployee.CurrentRow != null)
            {
                try
                {
                    this.txtEOV_EID.ReadOnly = true;
                    this.txtEOV_EID.Text = dgvEmployee.CurrentRow.Cells["EmployeeID"].Value?.ToString();
                    this.txtEOV_EN.Text = dgvEmployee.CurrentRow.Cells["EName"].Value?.ToString();
                    this.txtEOV_Salary.Text = dgvEmployee.CurrentRow.Cells["Salary"].Value?.ToString();
                    this.txtEOV_EE.Text = dgvEmployee.CurrentRow.Cells["EEmail"].Value?.ToString();
                    this.comboBoxER.Text = dgvEmployee.CurrentRow.Cells["Role"].Value?.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading Employee details: " + ex.Message);
                }
            }
        }

        private void txtEOV_ES_TextChanged(object sender, EventArgs e)
        {
            this.Sql = "SELECT * FROM Employee " +
               "WHERE EName LIKE '" + this.txtEOV_ES.Text + "%' " +
               "OR EmployeeID LIKE '" + this.txtEOV_ES.Text + "%';";
            this.PopulateGridView(this.Sql);
        }

        private void btnEOV_SD_Click_1(object sender, EventArgs e)
        {

            PopulateGridView();
            this.txtEOV_ES.Clear();
        }

        
        private void LoadReassignList(string oldEmpId)
        {
            string sql = "SELECT EmployeeID, EName FROM Employee WHERE EmployeeID <> '" + oldEmpId + "' ORDER BY EName;";
            DataTable dt = this.Da.ExecuteQueryTable(sql);
            comboBoxReassign.DataSource = dt;
            comboBoxReassign.DisplayMember = "EName";
            comboBoxReassign.ValueMember = "EmployeeID";
        }

        
        private int CountReferences(string empId)
        {
            int total = 0;

            // Account references
            var dtA = this.Da.ExecuteQueryTable("SELECT COUNT(*) AS C FROM Account WHERE EmployeeID = '" + empId + "';");
            total += Convert.ToInt32(dtA.Rows[0]["C"]);

            // Loan references
            var dtL = this.Da.ExecuteQueryTable("SELECT COUNT(*) AS C FROM Loan WHERE EmployeeID = '" + empId + "';");
            total += Convert.ToInt32(dtL.Rows[0]["C"]);

            return total;
        }


        private void btnEOV_D_Click_1(object sender, EventArgs e)
        {
            
            if (dgvEmployee.CurrentRow == null)
            {
                MessageBox.Show("Select an employee row first.");
                return;
            }

            string oldEmpId = dgvEmployee.CurrentRow.Cells["EmployeeID"].Value.ToString();
            string oldName = dgvEmployee.CurrentRow.Cells["EName"].Value.ToString();

            try
            {
                int refs = CountReferences(oldEmpId);

                
                if (refs > 0 && !comboBoxReassign.Visible)
                {
                    LoadReassignList(oldEmpId);

                    if (comboBoxReassign.Items.Count == 0)
                    {
                        MessageBox.Show("This employee has linked Accounts/Loans.\nCreate another employee to reassign to, then try again.");
                        return;
                    }

                    lblReassign.Visible = true;
                    comboBoxReassign.Visible = true;
                    MessageBox.Show("This employee is linked to Accounts/Loans.\nChoose a replacement in 'Reassign to:' and click Delete again.");
                    return;
                }

                
                if (refs > 0)
                {
                    if (comboBoxReassign.SelectedValue == null)
                    {
                        MessageBox.Show("Select an employee to reassign to.");
                        return;
                    }
                    string newEmpId = comboBoxReassign.SelectedValue.ToString();

                    if (newEmpId == oldEmpId)
                    {
                        MessageBox.Show("Cannot reassign to the same employee.");
                        return;
                    }

                    
                    string sqlAcc = "UPDATE Account SET EmployeeID = '" + newEmpId + "' WHERE EmployeeID = '" + oldEmpId + "';";
                    string sqlLoan = "UPDATE Loan SET EmployeeID = '" + newEmpId + "' WHERE EmployeeID = '" + oldEmpId + "';";
                    this.Da.ExecuteUpdateQuery(sqlAcc);
                    this.Da.ExecuteUpdateQuery(sqlLoan);
                }

                
                string sqlDel = "DELETE FROM Employee WHERE EmployeeID = '" + oldEmpId + "';";
                int count = this.Da.ExecuteUpdateQuery(sqlDel);

                if (count == 1)
                    MessageBox.Show(oldName + " has been deleted.");
                else
                    MessageBox.Show("Employee deletion failed.");

                
                lblReassign.Visible = false;
                comboBoxReassign.Visible = false;
                comboBoxReassign.DataSource = null;

                PopulateGridView();
                ClearAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during reassignment/deletion:\n" + ex.Message);
            }
        

        }
    }
}
