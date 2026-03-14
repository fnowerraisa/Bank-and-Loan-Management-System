namespace WindowsFormsApp1
{
    partial class ForgotPassword
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblfpid = new System.Windows.Forms.Label();
            this.lblfpemail = new System.Windows.Forms.Label();
            this.txtfpid = new System.Windows.Forms.TextBox();
            this.txtfpemail = new System.Windows.Forms.TextBox();
            this.btnfbverify = new System.Windows.Forms.Button();
            this.lblfpNew = new System.Windows.Forms.Label();
            this.txtfpNew = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblfpid
            // 
            this.lblfpid.AutoSize = true;
            this.lblfpid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfpid.Location = new System.Drawing.Point(54, 137);
            this.lblfpid.Name = "lblfpid";
            this.lblfpid.Size = new System.Drawing.Size(71, 20);
            this.lblfpid.TabIndex = 0;
            this.lblfpid.Text = "User ID";
            // 
            // lblfpemail
            // 
            this.lblfpemail.AutoSize = true;
            this.lblfpemail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfpemail.Location = new System.Drawing.Point(54, 191);
            this.lblfpemail.Name = "lblfpemail";
            this.lblfpemail.Size = new System.Drawing.Size(59, 20);
            this.lblfpemail.TabIndex = 1;
            this.lblfpemail.Text = "E-mail";
            this.lblfpemail.Click += new System.EventHandler(this.lblfpemail_Click);
            // 
            // txtfpid
            // 
            this.txtfpid.Location = new System.Drawing.Point(203, 137);
            this.txtfpid.Name = "txtfpid";
            this.txtfpid.Size = new System.Drawing.Size(219, 26);
            this.txtfpid.TabIndex = 2;
            // 
            // txtfpemail
            // 
            this.txtfpemail.Location = new System.Drawing.Point(203, 188);
            this.txtfpemail.Name = "txtfpemail";
            this.txtfpemail.Size = new System.Drawing.Size(219, 26);
            this.txtfpemail.TabIndex = 3;
            // 
            // btnfbverify
            // 
            this.btnfbverify.BackColor = System.Drawing.Color.CadetBlue;
            this.btnfbverify.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnfbverify.Location = new System.Drawing.Point(185, 299);
            this.btnfbverify.Name = "btnfbverify";
            this.btnfbverify.Size = new System.Drawing.Size(100, 35);
            this.btnfbverify.TabIndex = 4;
            this.btnfbverify.UseVisualStyleBackColor = false;
            this.btnfbverify.Click += new System.EventHandler(this.btnfbverify_Click);
            // 
            // lblfpNew
            // 
            this.lblfpNew.AutoSize = true;
            this.lblfpNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfpNew.Location = new System.Drawing.Point(54, 246);
            this.lblfpNew.Name = "lblfpNew";
            this.lblfpNew.Size = new System.Drawing.Size(125, 20);
            this.lblfpNew.TabIndex = 5;
            this.lblfpNew.Text = "New Password";
            // 
            // txtfpNew
            // 
            this.txtfpNew.Location = new System.Drawing.Point(203, 243);
            this.txtfpNew.Name = "txtfpNew";
            this.txtfpNew.Size = new System.Drawing.Size(219, 26);
            this.txtfpNew.TabIndex = 6;
            // 
            // ForgotPassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(478, 444);
            this.Controls.Add(this.txtfpNew);
            this.Controls.Add(this.lblfpNew);
            this.Controls.Add(this.btnfbverify);
            this.Controls.Add(this.txtfpemail);
            this.Controls.Add(this.txtfpid);
            this.Controls.Add(this.lblfpemail);
            this.Controls.Add(this.lblfpid);
            this.Name = "ForgotPassword";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ForgotPassword";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblfpid;
        private System.Windows.Forms.Label lblfpemail;
        private System.Windows.Forms.TextBox txtfpid;
        private System.Windows.Forms.TextBox txtfpemail;
        private System.Windows.Forms.Button btnfbverify;
        private System.Windows.Forms.Label lblfpNew;
        private System.Windows.Forms.TextBox txtfpNew;
    }
}