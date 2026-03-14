using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1;

namespace WindowsFormsApp1
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        
        private void txtuserid_Enter(object sender, EventArgs e)
        {
            if (txtuserid.Text == "User ID")
            {
                txtuserid.Text = "";
                txtuserid.ForeColor = Color.Black;
            }
        }

        private void txtuserid_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtuserid.Text))
            {
                txtuserid.Text = "User ID";
                txtuserid.ForeColor = Color.Gray;
            }
        }

        
        private void txtpassword_Enter(object sender, EventArgs e)
        {
            if (txtpassword.Text == "Password")
            {
                txtpassword.Text = "";
                txtpassword.ForeColor = Color.Black;
                txtpassword.UseSystemPasswordChar = true;
            }
        }

        private void txtpassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtpassword.Text))
            {
                txtpassword.UseSystemPasswordChar = false; 
                txtpassword.Text = "Password";
                txtpassword.ForeColor = Color.Gray;
            }
        }


        private void logoLOGIN_TextChanged(object sender, EventArgs e)
        {

        }
        
        private bool VerifyHash(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash)) return false;

            var parts = storedHash.Split('.');
            if (parts.Length != 3) return false;

            if (!int.TryParse(parts[0], out int iterations)) return false;
            byte[] salt;
            byte[] stored;
            try
            {
                salt = Convert.FromBase64String(parts[1]);
                stored = Convert.FromBase64String(parts[2]);
            }
            catch
            {
                return false;
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                byte[] computed = pbkdf2.GetBytes(stored.Length);
                return AreByteArraysEqual(stored, computed);
            }
        }

        private bool AreByteArraysEqual(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++)
                diff |= a[i] ^ b[i];
            return diff == 0;
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            
            string userId = txtuserid.Text.Trim();
            string password = txtpassword.Text;

            DataAccess da = new DataAccess();

            
            string sqlAdmin = "SELECT AdminPassword FROM Admin WHERE AdminID = @ID";
            var dsAdmin = da.ExecuteQuery(sqlAdmin, new SqlParameter("@ID", userId));
            if (dsAdmin != null && dsAdmin.Tables.Count > 0 && dsAdmin.Tables[0].Rows.Count == 1)
            {
                string stored = dsAdmin.Tables[0].Rows[0]["AdminPassword"].ToString();
                
                if (VerifyHash(password, stored) || stored == password)
                {
                    AdminPanel AP = new AdminPanel();
                    this.Hide();
                    AP.Show();
                    return;
                }
            }

            
            string sqlEmp = "SELECT EmployeeID, EPassword, Role FROM Employee WHERE EmployeeID = @ID";
            var dsEmp = da.ExecuteQuery(sqlEmp, new SqlParameter("@ID", userId));
            if (dsEmp != null && dsEmp.Tables.Count > 0 && dsEmp.Tables[0].Rows.Count == 1)
            {
                var row = dsEmp.Tables[0].Rows[0];
                string stored = row["EPassword"].ToString();
                if (VerifyHash(password, stored) || stored == password)
                {
                    string empID = row["EmployeeID"].ToString();
                    string role = row["Role"].ToString();

                    if (role == "Account Officer")
                    {
                        AccountManager AM = new AccountManager(empID);
                        this.Hide();
                        AM.Show();
                    }
                    else if (role == "Loan Officer")
                    {
                        Loan_Officer LO = new Loan_Officer(empID);
                        this.Hide();
                        LO.Show();
                    }
                    else
                    {
                        MessageBox.Show("Role not recognized.");
                    }
                    return;
                }
            }

            MessageBox.Show("Login Invalid!!!");
        

        }
                  

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ForgotPassword fp = new ForgotPassword();
            fp.Show();
        }
    }
}
