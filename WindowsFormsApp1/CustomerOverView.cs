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
    public partial class CustomerOverView : Form
    {
        private DataAccess Da { get; set; }
        private DataSet Ds { get; set; }
        private string Sql { get; set; }
        public CustomerOverView()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            PopulateGridView();
            GenerateCustomerID();
        }
        private void ClearAll()
        {
            this.txtCOV_CID.Clear();
            this.txtCOV_CID.ReadOnly = true;
            this.txtCOV_Name.Clear();
            this.txtCOV_Occupation.Clear();
            this.txtCOV_Income.Clear();
            this.dtpCOV_DOB.Value = DateTime.Today;
            this.txtCOV_Phone.Clear();
            this.txtCOV_NID.Clear();
            this.txtCOV_Search.Clear();
            GenerateCustomerID();
        }

        private void GenerateCustomerID()
        {
            this.Sql = "select * from Customer order by CustomerID desc;";
            DataTable Dt = this.Da.ExecuteQueryTable(this.Sql);
            string CustomerID = Dt.Rows[0]["CustomerID"].ToString();
            string[] str = CustomerID.Split('C');
            int n = Convert.ToInt32(str[1]);
            string newID = "C" + (++n).ToString("d4");
            this.txtCOV_CID.Text = newID;
        }
        private void PopulateGridView(string sql = "select * from Customer;")
        {
            this.Ds = this.Da.ExecuteQuery(sql);
            this.dgvCOV.AutoGenerateColumns = false;
            this.dgvCOV.DataSource = this.Ds.Tables[0];
        }

        private void btncovback_Click(object sender, EventArgs e)
        {
            AdminPanel AP = new AdminPanel();
            this.Hide();
            AP.Show();
        }

        private void btncovlogout_Click(object sender, EventArgs e)
        {
            Login L = new Login();
            this.Hide();
            L.Show();
        }

        private void btnC_Clear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btnC_ShowDetails_Click(object sender, EventArgs e)
        {
            PopulateGridView();
            this.txtCOV_Search.Clear();
        }

        private void txtCOV_Search_TextChanged(object sender, EventArgs e)
        {
            this.Sql = "SELECT * FROM Customer " +
               "WHERE CName LIKE '" + this.txtCOV_Search.Text + "%' " +
               "OR CustomerID LIKE '" + this.txtCOV_Search.Text + "%';";
            this.PopulateGridView(this.Sql);
        }

        private void btnC_Save_Click(object sender, EventArgs e)
        {
            
            try
            {
                this.Sql = "select * from Customer where CustomerID = '" + this.txtCOV_CID.Text + "';";
                this.Ds = this.Da.ExecuteQuery(this.Sql);

                if (this.Ds.Tables[0].Rows.Count == 1)
                {
                    
                    this.Sql = @"update Customer
                         set CName = '" + this.txtCOV_Name.Text + @"',
                             Occupation = '" + this.txtCOV_Occupation.Text + @"',
                             Income = '" + this.txtCOV_Income.Text.Replace(",", "") + @"',
                             CDOB = '" + this.dtpCOV_DOB.Value.ToString("yyyy-MM-dd") + @"',
                             CPhone = '" + this.txtCOV_Phone.Text + @"',
                             NationalID = '" + this.txtCOV_NID.Text + @"'
                         where CustomerID = '" + this.txtCOV_CID.Text + "';";

                    int count = this.Da.ExecuteUpdateQuery(this.Sql);
                    if (count == 1)
                        MessageBox.Show(this.txtCOV_Name.Text + " has been updated properly");
                    else
                        MessageBox.Show("Customer data updation failed");
                }
                else
                {                  
                    this.Sql = @"insert into Customer
                         (CustomerID, CName, Occupation, Income, CDOB, CPhone, NationalID, AdminID)
                         values ('" + this.txtCOV_CID.Text + "', '" + this.txtCOV_Name.Text + "', '" + this.txtCOV_Occupation.Text + "', '" + this.txtCOV_Income.Text.Replace(",", "") + @"', '" + this.dtpCOV_DOB.Value.ToString("yyyy-MM-dd") + "', '" + this.txtCOV_Phone.Text + "', '" + this.txtCOV_NID.Text + "', 'A001'); ";
        
                    int count = this.Da.ExecuteUpdateQuery(this.Sql);
                    if (count == 1)
                        MessageBox.Show(this.txtCOV_Name.Text + " has been added properly");
                    else
                        MessageBox.Show("Customer data insertion failed");
                }

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured during saving the Customer data\n\n" + exc.Message);
            }
        

        }

        private void btnC_Delete_Click(object sender, EventArgs e)
        {
            try
            {
                string CustomerID = this.dgvCOV.CurrentRow.Cells["CustomerID"].Value.ToString();
                string CName = this.dgvCOV.CurrentRow.Cells["CName"].Value.ToString();

                //  block delete if the customer still has accounts or loans
                string safeCid = CustomerID.Replace("'", "''");

                // accounts
                this.Sql = "SELECT COUNT(*) AS Cnt FROM Account WHERE CustomerID = '" + safeCid + "';";
                var accDt = this.Da.ExecuteQueryTable(this.Sql);
                int accCnt = Convert.ToInt32(accDt.Rows[0]["Cnt"]);

                // loans
                this.Sql = "SELECT COUNT(*) AS Cnt FROM Loan WHERE CustomerID = '" + safeCid + "';";
                var loanDt = this.Da.ExecuteQueryTable(this.Sql);
                int loanCnt = Convert.ToInt32(loanDt.Rows[0]["Cnt"]);

                if (accCnt > 0 || loanCnt > 0)
                {
                    MessageBox.Show(
                        "Cannot delete customer "+ CName +" "+ CustomerID + "\n" +
                        "They still have "+accCnt+" account(s) and "+loanCnt+" loan(s).\n" +
                        "Please delete/close those first.",
                        "Delete Blocked",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return; 
                }

                if (MessageBox.Show(
                "Delete customer "+ CName +" , "+ CustomerID +"?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;  
                }


                this.Sql = @"delete from Customer
                        where CustomerID = '" + CustomerID + "';";
                int count = this.Da.ExecuteUpdateQuery(this.Sql);
                if (count == 1)
                {
                    MessageBox.Show(CName + " has been deleted");
                }
                else
                {
                    MessageBox.Show("Customer data deletion failed");
                }
                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured during deletion\n" + exc.Message);
            }
        }

        private void dgvCOV_DoubleClick(object sender, EventArgs e)
        {
            if (dgvCOV.CurrentRow != null)
            {
                try
                {
                    this.txtCOV_CID.ReadOnly = true;
                    this.txtCOV_CID.Text = dgvCOV.CurrentRow.Cells["CustomerID"].Value?.ToString();
                    this.txtCOV_Name.Text = dgvCOV.CurrentRow.Cells["CName"].Value?.ToString();
                    this.txtCOV_Occupation.Text = dgvCOV.CurrentRow.Cells["Occupation"].Value?.ToString();
                    this.txtCOV_Income.Text = dgvCOV.CurrentRow.Cells["Income"].Value?.ToString();
                    if (DateTime.TryParse(dgvCOV.CurrentRow.Cells["CDOB"].Value?.ToString(), out DateTime dob))
                    {
                        this.dtpCOV_DOB.Value = dob;
                    }
                    else
                    {
                        this.dtpCOV_DOB.Value = DateTime.Today;
                    }

                    this.txtCOV_Phone.Text = dgvCOV.CurrentRow.Cells["CPhone"].Value?.ToString();
                    this.txtCOV_NID.Text = dgvCOV.CurrentRow.Cells["NationalID"].Value?.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading customer details: " + ex.Message);
                }
            }
        }
    }
}
