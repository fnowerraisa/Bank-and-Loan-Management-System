namespace WindowsFormsApp1
{
    partial class AdminPanel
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
            this.btnEOV = new System.Windows.Forms.Button();
            this.btnCOV = new System.Windows.Forms.Button();
            this.comboBoxBS = new System.Windows.Forms.ComboBox();
            this.txtBS = new System.Windows.Forms.TextBox();
            this.btnlogout = new System.Windows.Forms.Button();
            this.pngBS = new System.Windows.Forms.PictureBox();
            this.pngCOV = new System.Windows.Forms.PictureBox();
            this.pngEOV = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pngBS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pngCOV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pngEOV)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnEOV
            // 
            this.btnEOV.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnEOV.Font = new System.Drawing.Font("Cooper Black", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEOV.ForeColor = System.Drawing.SystemColors.Control;
            this.btnEOV.Location = new System.Drawing.Point(55, 184);
            this.btnEOV.Name = "btnEOV";
            this.btnEOV.Size = new System.Drawing.Size(188, 45);
            this.btnEOV.TabIndex = 0;
            this.btnEOV.Text = "Employee Overview";
            this.btnEOV.UseVisualStyleBackColor = false;
            this.btnEOV.Click += new System.EventHandler(this.btnEOV_Click_1);
            // 
            // btnCOV
            // 
            this.btnCOV.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnCOV.Font = new System.Drawing.Font("Cooper Black", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCOV.ForeColor = System.Drawing.SystemColors.Control;
            this.btnCOV.Location = new System.Drawing.Point(288, 184);
            this.btnCOV.Name = "btnCOV";
            this.btnCOV.Size = new System.Drawing.Size(188, 48);
            this.btnCOV.TabIndex = 1;
            this.btnCOV.Text = "Customer Overview";
            this.btnCOV.UseVisualStyleBackColor = false;
            this.btnCOV.Click += new System.EventHandler(this.btnCOV_Click_1);
            // 
            // comboBoxBS
            // 
            this.comboBoxBS.BackColor = System.Drawing.Color.DarkSlateGray;
            this.comboBoxBS.DropDownWidth = 151;
            this.comboBoxBS.ForeColor = System.Drawing.SystemColors.Control;
            this.comboBoxBS.FormattingEnabled = true;
            this.comboBoxBS.Items.AddRange(new object[] {
            "Account",
            "Loan"});
            this.comboBoxBS.Location = new System.Drawing.Point(692, 182);
            this.comboBoxBS.Name = "comboBoxBS";
            this.comboBoxBS.Size = new System.Drawing.Size(31, 28);
            this.comboBoxBS.TabIndex = 2;
            this.comboBoxBS.SelectedIndexChanged += new System.EventHandler(this.comboBoxBS_SelectedIndexChanged);
            // 
            // txtBS
            // 
            this.txtBS.BackColor = System.Drawing.Color.DarkSlateGray;
            this.txtBS.Font = new System.Drawing.Font("Cooper Black", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBS.ForeColor = System.Drawing.SystemColors.Control;
            this.txtBS.Location = new System.Drawing.Point(535, 184);
            this.txtBS.Name = "txtBS";
            this.txtBS.Size = new System.Drawing.Size(151, 26);
            this.txtBS.TabIndex = 3;
            this.txtBS.Text = "Bank Services";
            this.txtBS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnlogout
            // 
            this.btnlogout.BackColor = System.Drawing.Color.Transparent;
            this.btnlogout.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnlogout.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogout.Location = new System.Drawing.Point(664, 379);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(124, 44);
            this.btnlogout.TabIndex = 4;
            this.btnlogout.Text = "LOGOUT";
            this.btnlogout.UseVisualStyleBackColor = false;
            this.btnlogout.Click += new System.EventHandler(this.btnlogout_Click_1);
            // 
            // pngBS
            // 
            this.pngBS.Image = global::WindowsFormsApp1.Properties.Resources.Bank_service;
            this.pngBS.Location = new System.Drawing.Point(535, 57);
            this.pngBS.Name = "pngBS";
            this.pngBS.Size = new System.Drawing.Size(188, 121);
            this.pngBS.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pngBS.TabIndex = 7;
            this.pngBS.TabStop = false;
            // 
            // pngCOV
            // 
            this.pngCOV.Image = global::WindowsFormsApp1.Properties.Resources.Customer;
            this.pngCOV.Location = new System.Drawing.Point(288, 57);
            this.pngCOV.Name = "pngCOV";
            this.pngCOV.Size = new System.Drawing.Size(188, 121);
            this.pngCOV.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pngCOV.TabIndex = 6;
            this.pngCOV.TabStop = false;
            // 
            // pngEOV
            // 
            this.pngEOV.Image = global::WindowsFormsApp1.Properties.Resources.Employee;
            this.pngEOV.Location = new System.Drawing.Point(55, 57);
            this.pngEOV.Name = "pngEOV";
            this.pngEOV.Size = new System.Drawing.Size(188, 121);
            this.pngEOV.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pngEOV.TabIndex = 5;
            this.pngEOV.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.pngEOV);
            this.panel1.Controls.Add(this.comboBoxBS);
            this.panel1.Controls.Add(this.txtBS);
            this.panel1.Controls.Add(this.pngBS);
            this.panel1.Controls.Add(this.btnCOV);
            this.panel1.Controls.Add(this.btnEOV);
            this.panel1.Controls.Add(this.pngCOV);
            this.panel1.Location = new System.Drawing.Point(12, 81);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(776, 277);
            this.panel1.TabIndex = 8;
            // 
            // richTextBox1
            // 
            this.richTextBox1.BackColor = System.Drawing.Color.DarkGray;
            this.richTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.richTextBox1.Font = new System.Drawing.Font("Elephant", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBox1.ForeColor = System.Drawing.Color.White;
            this.richTextBox1.Location = new System.Drawing.Point(273, 12);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(257, 46);
            this.richTextBox1.TabIndex = 9;
            this.richTextBox1.Text = "   Welcome, Admin!";
            // 
            // AdminPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.CadetBlue;
            this.ClientSize = new System.Drawing.Size(800, 437);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnlogout);
            this.Name = "AdminPanel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminPanel";
            ((System.ComponentModel.ISupportInitialize)(this.pngBS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pngCOV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pngEOV)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnEOV;
        private System.Windows.Forms.Button btnCOV;
        private System.Windows.Forms.ComboBox comboBoxBS;
        private System.Windows.Forms.TextBox txtBS;
        private System.Windows.Forms.Button btnlogout;
        private System.Windows.Forms.PictureBox pngEOV;
        private System.Windows.Forms.PictureBox pngCOV;
        private System.Windows.Forms.PictureBox pngBS;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RichTextBox richTextBox1;
    }
}