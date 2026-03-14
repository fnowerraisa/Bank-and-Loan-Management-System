namespace WindowsFormsApp1
{
    partial class EmployeeOverView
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
            this.btneovback = new System.Windows.Forms.Button();
            this.btneovlogout = new System.Windows.Forms.Button();
            this.lblEOV_EID = new System.Windows.Forms.Label();
            this.lblEOV_EN = new System.Windows.Forms.Label();
            this.lblEOV_EE = new System.Windows.Forms.Label();
            this.lblEOV_ER = new System.Windows.Forms.Label();
            this.txtEOV_EID = new System.Windows.Forms.TextBox();
            this.txtEOV_EE = new System.Windows.Forms.TextBox();
            this.btnEOV_S = new System.Windows.Forms.Button();
            this.btnEOV_D = new System.Windows.Forms.Button();
            this.btnEOV_C = new System.Windows.Forms.Button();
            this.btnEOV_SD = new System.Windows.Forms.Button();
            this.lblEOV_ES = new System.Windows.Forms.Label();
            this.txtEOV_ES = new System.Windows.Forms.TextBox();
            this.comboBoxER = new System.Windows.Forms.ComboBox();
            this.dgvEmployee = new System.Windows.Forms.DataGridView();
            this.EmployeeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Role = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WSDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Salary = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtEOV_EN = new System.Windows.Forms.TextBox();
            this.lblReassign = new System.Windows.Forms.Label();
            this.comboBoxReassign = new System.Windows.Forms.ComboBox();
            this.lblEOV_Salary = new System.Windows.Forms.Label();
            this.txtEOV_Salary = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployee)).BeginInit();
            this.SuspendLayout();
            // 
            // btneovback
            // 
            this.btneovback.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btneovback.Location = new System.Drawing.Point(12, 623);
            this.btneovback.Name = "btneovback";
            this.btneovback.Size = new System.Drawing.Size(121, 44);
            this.btneovback.TabIndex = 0;
            this.btneovback.Text = "Back";
            this.btneovback.UseVisualStyleBackColor = true;
            this.btneovback.Click += new System.EventHandler(this.button1_Click);
            // 
            // btneovlogout
            // 
            this.btneovlogout.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btneovlogout.Location = new System.Drawing.Point(934, 623);
            this.btneovlogout.Name = "btneovlogout";
            this.btneovlogout.Size = new System.Drawing.Size(121, 44);
            this.btneovlogout.TabIndex = 1;
            this.btneovlogout.Text = "LOGOUT";
            this.btneovlogout.UseVisualStyleBackColor = true;
            this.btneovlogout.Click += new System.EventHandler(this.btneovlogout_Click);
            // 
            // lblEOV_EID
            // 
            this.lblEOV_EID.AutoSize = true;
            this.lblEOV_EID.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEOV_EID.Location = new System.Drawing.Point(66, 38);
            this.lblEOV_EID.Name = "lblEOV_EID";
            this.lblEOV_EID.Size = new System.Drawing.Size(119, 23);
            this.lblEOV_EID.TabIndex = 2;
            this.lblEOV_EID.Text = "Employee ID";
            // 
            // lblEOV_EN
            // 
            this.lblEOV_EN.AutoSize = true;
            this.lblEOV_EN.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEOV_EN.Location = new System.Drawing.Point(66, 90);
            this.lblEOV_EN.Name = "lblEOV_EN";
            this.lblEOV_EN.Size = new System.Drawing.Size(59, 23);
            this.lblEOV_EN.TabIndex = 3;
            this.lblEOV_EN.Text = "Name";
            // 
            // lblEOV_EE
            // 
            this.lblEOV_EE.AutoSize = true;
            this.lblEOV_EE.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEOV_EE.Location = new System.Drawing.Point(66, 145);
            this.lblEOV_EE.Name = "lblEOV_EE";
            this.lblEOV_EE.Size = new System.Drawing.Size(58, 23);
            this.lblEOV_EE.TabIndex = 5;
            this.lblEOV_EE.Text = "Email";
            // 
            // lblEOV_ER
            // 
            this.lblEOV_ER.AutoSize = true;
            this.lblEOV_ER.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEOV_ER.Location = new System.Drawing.Point(67, 200);
            this.lblEOV_ER.Name = "lblEOV_ER";
            this.lblEOV_ER.Size = new System.Drawing.Size(49, 23);
            this.lblEOV_ER.TabIndex = 6;
            this.lblEOV_ER.Text = "Role";
            // 
            // txtEOV_EID
            // 
            this.txtEOV_EID.Location = new System.Drawing.Point(212, 38);
            this.txtEOV_EID.Name = "txtEOV_EID";
            this.txtEOV_EID.Size = new System.Drawing.Size(317, 26);
            this.txtEOV_EID.TabIndex = 7;
            // 
            // txtEOV_EE
            // 
            this.txtEOV_EE.Location = new System.Drawing.Point(212, 145);
            this.txtEOV_EE.Name = "txtEOV_EE";
            this.txtEOV_EE.Size = new System.Drawing.Size(317, 26);
            this.txtEOV_EE.TabIndex = 10;
            // 
            // btnEOV_S
            // 
            this.btnEOV_S.BackColor = System.Drawing.Color.Green;
            this.btnEOV_S.Font = new System.Drawing.Font("Bell MT", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEOV_S.Location = new System.Drawing.Point(610, 90);
            this.btnEOV_S.Name = "btnEOV_S";
            this.btnEOV_S.Size = new System.Drawing.Size(162, 50);
            this.btnEOV_S.TabIndex = 12;
            this.btnEOV_S.Text = "Save";
            this.btnEOV_S.UseVisualStyleBackColor = false;
            this.btnEOV_S.Click += new System.EventHandler(this.btnEOV_S_Click_1);
            // 
            // btnEOV_D
            // 
            this.btnEOV_D.BackColor = System.Drawing.Color.Red;
            this.btnEOV_D.Font = new System.Drawing.Font("Bell MT", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEOV_D.Location = new System.Drawing.Point(836, 90);
            this.btnEOV_D.Name = "btnEOV_D";
            this.btnEOV_D.Size = new System.Drawing.Size(162, 50);
            this.btnEOV_D.TabIndex = 13;
            this.btnEOV_D.Text = "Delete";
            this.btnEOV_D.UseVisualStyleBackColor = false;
            this.btnEOV_D.Click += new System.EventHandler(this.btnEOV_D_Click_1);
            // 
            // btnEOV_C
            // 
            this.btnEOV_C.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnEOV_C.Font = new System.Drawing.Font("Bell MT", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEOV_C.Location = new System.Drawing.Point(610, 233);
            this.btnEOV_C.Name = "btnEOV_C";
            this.btnEOV_C.Size = new System.Drawing.Size(162, 50);
            this.btnEOV_C.TabIndex = 14;
            this.btnEOV_C.Text = "Clear";
            this.btnEOV_C.UseVisualStyleBackColor = false;
            this.btnEOV_C.Click += new System.EventHandler(this.btnEOV_C_Click);
            // 
            // btnEOV_SD
            // 
            this.btnEOV_SD.Font = new System.Drawing.Font("Bell MT", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEOV_SD.Location = new System.Drawing.Point(836, 233);
            this.btnEOV_SD.Name = "btnEOV_SD";
            this.btnEOV_SD.Size = new System.Drawing.Size(162, 50);
            this.btnEOV_SD.TabIndex = 15;
            this.btnEOV_SD.Text = "Show Details";
            this.btnEOV_SD.UseVisualStyleBackColor = true;
            this.btnEOV_SD.Click += new System.EventHandler(this.btnEOV_SD_Click_1);
            // 
            // lblEOV_ES
            // 
            this.lblEOV_ES.AutoSize = true;
            this.lblEOV_ES.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEOV_ES.Location = new System.Drawing.Point(70, 323);
            this.lblEOV_ES.Name = "lblEOV_ES";
            this.lblEOV_ES.Size = new System.Drawing.Size(68, 23);
            this.lblEOV_ES.TabIndex = 16;
            this.lblEOV_ES.Text = "Search";
            // 
            // txtEOV_ES
            // 
            this.txtEOV_ES.Location = new System.Drawing.Point(212, 323);
            this.txtEOV_ES.Name = "txtEOV_ES";
            this.txtEOV_ES.Size = new System.Drawing.Size(317, 26);
            this.txtEOV_ES.TabIndex = 17;
            this.txtEOV_ES.TextChanged += new System.EventHandler(this.txtEOV_ES_TextChanged);
            // 
            // comboBoxER
            // 
            this.comboBoxER.FormattingEnabled = true;
            this.comboBoxER.Items.AddRange(new object[] {
            "Account Officer",
            "Loan Officer"});
            this.comboBoxER.Location = new System.Drawing.Point(212, 200);
            this.comboBoxER.Name = "comboBoxER";
            this.comboBoxER.Size = new System.Drawing.Size(317, 28);
            this.comboBoxER.TabIndex = 18;
            // 
            // dgvEmployee
            // 
            this.dgvEmployee.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmployee.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmployee.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.EmployeeID,
            this.EName,
            this.EEmail,
            this.Role,
            this.WSDate,
            this.Salary});
            this.dgvEmployee.Location = new System.Drawing.Point(12, 386);
            this.dgvEmployee.MultiSelect = false;
            this.dgvEmployee.Name = "dgvEmployee";
            this.dgvEmployee.RowHeadersWidth = 62;
            this.dgvEmployee.RowTemplate.Height = 28;
            this.dgvEmployee.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmployee.Size = new System.Drawing.Size(1043, 227);
            this.dgvEmployee.TabIndex = 19;
            this.dgvEmployee.DoubleClick += new System.EventHandler(this.dgvEmployee_DoubleClick);
            // 
            // EmployeeID
            // 
            this.EmployeeID.DataPropertyName = "EmployeeID";
            this.EmployeeID.HeaderText = "Employee ID";
            this.EmployeeID.MinimumWidth = 8;
            this.EmployeeID.Name = "EmployeeID";
            // 
            // EName
            // 
            this.EName.DataPropertyName = "EName";
            this.EName.HeaderText = "Name";
            this.EName.MinimumWidth = 8;
            this.EName.Name = "EName";
            // 
            // EEmail
            // 
            this.EEmail.DataPropertyName = "EEmail";
            this.EEmail.HeaderText = "Email";
            this.EEmail.MinimumWidth = 8;
            this.EEmail.Name = "EEmail";
            // 
            // Role
            // 
            this.Role.DataPropertyName = "Role";
            this.Role.HeaderText = "Role";
            this.Role.MinimumWidth = 8;
            this.Role.Name = "Role";
            // 
            // WSDate
            // 
            this.WSDate.DataPropertyName = "WSDate";
            this.WSDate.HeaderText = "Enlistment  Date";
            this.WSDate.MinimumWidth = 8;
            this.WSDate.Name = "WSDate";
            // 
            // Salary
            // 
            this.Salary.DataPropertyName = "Salary";
            this.Salary.HeaderText = "Salary";
            this.Salary.MinimumWidth = 8;
            this.Salary.Name = "Salary";
            // 
            // txtEOV_EN
            // 
            this.txtEOV_EN.Location = new System.Drawing.Point(212, 90);
            this.txtEOV_EN.Name = "txtEOV_EN";
            this.txtEOV_EN.Size = new System.Drawing.Size(317, 26);
            this.txtEOV_EN.TabIndex = 8;
            // 
            // lblReassign
            // 
            this.lblReassign.AutoSize = true;
            this.lblReassign.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReassign.Location = new System.Drawing.Point(573, 323);
            this.lblReassign.Name = "lblReassign";
            this.lblReassign.Size = new System.Drawing.Size(85, 23);
            this.lblReassign.TabIndex = 20;
            this.lblReassign.Text = "Reassign";
            this.lblReassign.Visible = false;
            // 
            // comboBoxReassign
            // 
            this.comboBoxReassign.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxReassign.FormattingEnabled = true;
            this.comboBoxReassign.Location = new System.Drawing.Point(681, 323);
            this.comboBoxReassign.Name = "comboBoxReassign";
            this.comboBoxReassign.Size = new System.Drawing.Size(249, 28);
            this.comboBoxReassign.TabIndex = 21;
            this.comboBoxReassign.Visible = false;
            // 
            // lblEOV_Salary
            // 
            this.lblEOV_Salary.AutoSize = true;
            this.lblEOV_Salary.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEOV_Salary.Location = new System.Drawing.Point(70, 262);
            this.lblEOV_Salary.Name = "lblEOV_Salary";
            this.lblEOV_Salary.Size = new System.Drawing.Size(64, 23);
            this.lblEOV_Salary.TabIndex = 22;
            this.lblEOV_Salary.Text = "Salary";
            // 
            // txtEOV_Salary
            // 
            this.txtEOV_Salary.Location = new System.Drawing.Point(212, 262);
            this.txtEOV_Salary.Name = "txtEOV_Salary";
            this.txtEOV_Salary.Size = new System.Drawing.Size(317, 26);
            this.txtEOV_Salary.TabIndex = 23;
            // 
            // EmployeeOverView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 679);
            this.Controls.Add(this.txtEOV_Salary);
            this.Controls.Add(this.lblEOV_Salary);
            this.Controls.Add(this.comboBoxReassign);
            this.Controls.Add(this.lblReassign);
            this.Controls.Add(this.dgvEmployee);
            this.Controls.Add(this.comboBoxER);
            this.Controls.Add(this.txtEOV_ES);
            this.Controls.Add(this.lblEOV_ES);
            this.Controls.Add(this.btnEOV_SD);
            this.Controls.Add(this.btnEOV_C);
            this.Controls.Add(this.btnEOV_D);
            this.Controls.Add(this.btnEOV_S);
            this.Controls.Add(this.txtEOV_EE);
            this.Controls.Add(this.txtEOV_EN);
            this.Controls.Add(this.txtEOV_EID);
            this.Controls.Add(this.lblEOV_ER);
            this.Controls.Add(this.lblEOV_EE);
            this.Controls.Add(this.lblEOV_EN);
            this.Controls.Add(this.lblEOV_EID);
            this.Controls.Add(this.btneovlogout);
            this.Controls.Add(this.btneovback);
            this.Name = "EmployeeOverView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EmployeeOverView";
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployee)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btneovback;
        private System.Windows.Forms.Button btneovlogout;
        private System.Windows.Forms.Label lblEOV_EID;
        private System.Windows.Forms.Label lblEOV_EN;
        private System.Windows.Forms.Label lblEOV_EE;
        private System.Windows.Forms.Label lblEOV_ER;
        private System.Windows.Forms.TextBox txtEOV_EID;
        private System.Windows.Forms.TextBox txtEOV_EE;
        private System.Windows.Forms.Button btnEOV_S;
        private System.Windows.Forms.Button btnEOV_D;
        private System.Windows.Forms.Button btnEOV_C;
        private System.Windows.Forms.Button btnEOV_SD;
        private System.Windows.Forms.Label lblEOV_ES;
        private System.Windows.Forms.TextBox txtEOV_ES;
        private System.Windows.Forms.ComboBox comboBoxER;
        private System.Windows.Forms.DataGridView dgvEmployee;
        private System.Windows.Forms.TextBox txtEOV_EN;
        private System.Windows.Forms.Label lblReassign;
        private System.Windows.Forms.ComboBox comboBoxReassign;
        private System.Windows.Forms.Label lblEOV_Salary;
        private System.Windows.Forms.TextBox txtEOV_Salary;
        private System.Windows.Forms.DataGridViewTextBoxColumn EmployeeID;
        private System.Windows.Forms.DataGridViewTextBoxColumn EName;
        private System.Windows.Forms.DataGridViewTextBoxColumn EEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn Role;
        private System.Windows.Forms.DataGridViewTextBoxColumn WSDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Salary;
    }
}