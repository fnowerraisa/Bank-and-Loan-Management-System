using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ForgotPassword : Form
    {
        public ForgotPassword()
        {
            InitializeComponent();
            txtfpNew.Enabled = false;
            txtfpNew.UseSystemPasswordChar = true;
            btnfbverify.Text = "Verify";
        }

        private void lblfpemail_Click(object sender, EventArgs e)
        {

        }
        private string CreateHash(string password, int iterations = 10000, int saltSize = 16, int hashSize = 32)
            {
                byte[] salt = new byte[saltSize];
                using (var rng = RandomNumberGenerator.Create())
                {
                    rng.GetBytes(salt);
                }

                using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                {
                    byte[] hash = pbkdf2.GetBytes(hashSize);
                    return $"{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
                }
            }

        private bool VerifyHash(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash)) return false;
            var parts = storedHash.Split('.');
            if (parts.Length != 3) return false;

            int iterations = int.Parse(parts[0]);
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] stored = Convert.FromBase64String(parts[2]);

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

        private enum UserType { None, Admin, Employee }
        private UserType verifiedAs = UserType.None;

        private void btnfbverify_Click(object sender, EventArgs e)
        {
            
            string id = txtfpid.Text.Trim();
            string email = txtfpemail.Text.Trim();
            string newPass = txtfpNew.Text;

            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter both ID and Email.");
                return;
            }

            
            if (!txtfpNew.Enabled)
            {
                DataAccess da = new DataAccess();

                string sqlAdmin = "SELECT COUNT(1) AS C FROM Admin WHERE AdminID = @ID AND AdminEmail = @Email";
                var dsAdmin = da.ExecuteQuery(sqlAdmin,
                    new SqlParameter("@ID", id),
                    new SqlParameter("@Email", email));

                if (dsAdmin != null && dsAdmin.Tables.Count > 0 && Convert.ToInt32(dsAdmin.Tables[0].Rows[0]["C"]) == 1)
                {
                    verifiedAs = UserType.Admin;
                    txtfpNew.Enabled = true;
                    txtfpNew.Clear();
                    txtfpNew.Focus();
                    btnfbverify.Text = "Update Password";
                    MessageBox.Show("Verified as Admin. Enter new password and click 'Update Password'.");
                    return;
                }

                string sqlEmp = "SELECT COUNT(1) AS C FROM Employee WHERE EmployeeID = @ID AND EEmail = @Email";
                var dsEmp = da.ExecuteQuery(sqlEmp,
                    new SqlParameter("@ID", id),
                    new SqlParameter("@Email", email));

                if (dsEmp != null && dsEmp.Tables.Count > 0 && Convert.ToInt32(dsEmp.Tables[0].Rows[0]["C"]) == 1)
                {
                    verifiedAs = UserType.Employee;
                    txtfpNew.Enabled = true;
                    txtfpNew.Clear();
                    txtfpNew.Focus();
                    btnfbverify.Text = "Update Password";
                    MessageBox.Show("Verified as Employee. Enter new password and click 'Update Password'.");
                    return;
                }

                verifiedAs = UserType.None;
                MessageBox.Show("Invalid ID or Email!");
            }
            else
            {
                
                if (verifiedAs == UserType.None)
                {
                    MessageBox.Show("Please verify first.");
                    txtfpNew.Enabled = false;
                    btnfbverify.Text = "Verify";
                    return;
                }

                if (string.IsNullOrEmpty(newPass))
                {
                    MessageBox.Show("Please enter the new password.");
                    return;
                }

                DataAccess da = new DataAccess();
                int rows = 0;

                if (verifiedAs == UserType.Admin)
                {
                    string sqlUpdate = "UPDATE Admin SET AdminPassword = @NewPass WHERE AdminID = @ID AND AdminEmail = @Email";
                    rows = da.ExecuteUpdateQuery(sqlUpdate,
                        new SqlParameter("@NewPass", CreateHash(newPass)),
                        new SqlParameter("@ID", id),
                        new SqlParameter("@Email", email));
                }
                else 
                {
                    string sqlUpdate = "UPDATE Employee SET EPassword = @NewPass WHERE EmployeeID = @ID AND EEmail = @Email";
                    rows = da.ExecuteUpdateQuery(sqlUpdate,
                        new SqlParameter("@NewPass", CreateHash(newPass)),
                        new SqlParameter("@ID", id),
                        new SqlParameter("@Email", email));
                }

                if (rows == 1)
                {
                    MessageBox.Show("Password updated successfully.");
                    this.Close(); 
                }
                else
                {
                    MessageBox.Show("Update failed. Please try again.");
                }
            
            }


        }
    }
}
