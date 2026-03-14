namespace WindowsFormsApp1
{
    partial class Login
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
            this.txtpassword = new System.Windows.Forms.TextBox();
            this.logoLOGIN = new System.Windows.Forms.TextBox();
            this.txtuserid = new System.Windows.Forms.MaskedTextBox();
            this.btnlogin = new System.Windows.Forms.Button();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblbankname = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtpassword
            // 
            this.txtpassword.ForeColor = System.Drawing.Color.Gray;
            this.txtpassword.Location = new System.Drawing.Point(713, 262);
            this.txtpassword.Name = "txtpassword";
            this.txtpassword.Size = new System.Drawing.Size(344, 26);
            this.txtpassword.TabIndex = 0;
            this.txtpassword.Text = "Password";
            this.txtpassword.Enter += new System.EventHandler(this.txtpassword_Enter);
            this.txtpassword.Leave += new System.EventHandler(this.txtpassword_Leave);
            // 
            // logoLOGIN
            // 
            this.logoLOGIN.BackColor = System.Drawing.Color.White;
            this.logoLOGIN.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.logoLOGIN.Font = new System.Drawing.Font("Franklin Gothic Heavy", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logoLOGIN.ForeColor = System.Drawing.Color.CadetBlue;
            this.logoLOGIN.Location = new System.Drawing.Point(811, 105);
            this.logoLOGIN.Name = "logoLOGIN";
            this.logoLOGIN.Size = new System.Drawing.Size(132, 50);
            this.logoLOGIN.TabIndex = 1;
            this.logoLOGIN.Text = "LOGIN";
            this.logoLOGIN.TextChanged += new System.EventHandler(this.logoLOGIN_TextChanged);
            // 
            // txtuserid
            // 
            this.txtuserid.ForeColor = System.Drawing.Color.Gray;
            this.txtuserid.Location = new System.Drawing.Point(713, 209);
            this.txtuserid.Name = "txtuserid";
            this.txtuserid.Size = new System.Drawing.Size(344, 26);
            this.txtuserid.TabIndex = 2;
            this.txtuserid.Text = "User ID";
            this.txtuserid.Enter += new System.EventHandler(this.txtuserid_Enter);
            this.txtuserid.Leave += new System.EventHandler(this.txtuserid_Leave);
            // 
            // btnlogin
            // 
            this.btnlogin.BackColor = System.Drawing.Color.CadetBlue;
            this.btnlogin.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnlogin.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogin.Location = new System.Drawing.Point(713, 311);
            this.btnlogin.Name = "btnlogin";
            this.btnlogin.Size = new System.Drawing.Size(344, 39);
            this.btnlogin.TabIndex = 5;
            this.btnlogin.Text = "LOGIN";
            this.btnlogin.UseVisualStyleBackColor = false;
            this.btnlogin.Click += new System.EventHandler(this.btnlogin_Click);
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Location = new System.Drawing.Point(793, 362);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(176, 20);
            this.linkLabel1.TabIndex = 6;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Forgot Your Password?";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.OKBX0Z0;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.lblbankname);
            this.panel1.Location = new System.Drawing.Point(0, -3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(608, 597);
            this.panel1.TabIndex = 7;
            // 
            // lblbankname
            // 
            this.lblbankname.AutoSize = true;
            this.lblbankname.BackColor = System.Drawing.Color.Transparent;
            this.lblbankname.Font = new System.Drawing.Font("Franklin Gothic Heavy", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblbankname.ForeColor = System.Drawing.Color.White;
            this.lblbankname.Location = new System.Drawing.Point(190, 50);
            this.lblbankname.Name = "lblbankname";
            this.lblbankname.Size = new System.Drawing.Size(226, 42);
            this.lblbankname.TabIndex = 0;
            this.lblbankname.Text = "TRUST BANK";
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1163, 591);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.btnlogin);
            this.Controls.Add(this.txtuserid);
            this.Controls.Add(this.logoLOGIN);
            this.Controls.Add(this.txtpassword);
            this.Name = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtpassword;
        private System.Windows.Forms.TextBox logoLOGIN;
        private System.Windows.Forms.MaskedTextBox txtuserid;
        private System.Windows.Forms.Button btnlogin;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblbankname;
    }
}

