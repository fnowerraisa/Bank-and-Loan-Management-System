namespace WindowsFormsApp1
{
    partial class AccountInfo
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
            this.txtAcID = new System.Windows.Forms.TextBox();
            this.txtAI_CID = new System.Windows.Forms.TextBox();
            this.txtAI_Balance = new System.Windows.Forms.TextBox();
            this.btnAI_Save = new System.Windows.Forms.Button();
            this.btnAI_ShowDetails = new System.Windows.Forms.Button();
            this.btnAI_Delete = new System.Windows.Forms.Button();
            this.btnAI_Clear = new System.Windows.Forms.Button();
            this.txtAI_Search = new System.Windows.Forms.TextBox();
            this.lblAcID = new System.Windows.Forms.Label();
            this.lblAI_Balance = new System.Windows.Forms.Label();
            this.lblAI_Type = new System.Windows.Forms.Label();
            this.lblAI_CID = new System.Windows.Forms.Label();
            this.lblAI_Search = new System.Windows.Forms.Label();
            this.lblAI_Status = new System.Windows.Forms.Label();
            this.btnAI_Back = new System.Windows.Forms.Button();
            this.btnAI_Logout = new System.Windows.Forms.Button();
            this.dgvAccount = new System.Windows.Forms.DataGridView();
            this.AccountID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AccountType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Balance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OpenDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LastInterestApplied = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EmployeeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.comboBoxAI_Type = new System.Windows.Forms.ComboBox();
            this.comboBoxAI_Status = new System.Windows.Forms.ComboBox();
            this.txtAIDeposit = new System.Windows.Forms.TextBox();
            this.txtAIWithdraw = new System.Windows.Forms.TextBox();
            this.btnAIDeposit = new System.Windows.Forms.Button();
            this.btnAIWithdraw = new System.Windows.Forms.Button();
            this.lblAITransaction = new System.Windows.Forms.Label();
            this.panelTransaction = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccount)).BeginInit();
            this.panelTransaction.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtAcID
            // 
            this.txtAcID.Location = new System.Drawing.Point(179, 33);
            this.txtAcID.Name = "txtAcID";
            this.txtAcID.Size = new System.Drawing.Size(209, 26);
            this.txtAcID.TabIndex = 3;
            // 
            // txtAI_CID
            // 
            this.txtAI_CID.Location = new System.Drawing.Point(179, 77);
            this.txtAI_CID.Name = "txtAI_CID";
            this.txtAI_CID.Size = new System.Drawing.Size(209, 26);
            this.txtAI_CID.TabIndex = 9;
            // 
            // txtAI_Balance
            // 
            this.txtAI_Balance.Location = new System.Drawing.Point(179, 221);
            this.txtAI_Balance.Name = "txtAI_Balance";
            this.txtAI_Balance.Size = new System.Drawing.Size(209, 26);
            this.txtAI_Balance.TabIndex = 13;
            // 
            // btnAI_Save
            // 
            this.btnAI_Save.BackColor = System.Drawing.Color.ForestGreen;
            this.btnAI_Save.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAI_Save.Location = new System.Drawing.Point(513, 29);
            this.btnAI_Save.Name = "btnAI_Save";
            this.btnAI_Save.Size = new System.Drawing.Size(143, 52);
            this.btnAI_Save.TabIndex = 14;
            this.btnAI_Save.Text = "Save";
            this.btnAI_Save.UseVisualStyleBackColor = false;
            this.btnAI_Save.Click += new System.EventHandler(this.btnAI_Save_Click);
            // 
            // btnAI_ShowDetails
            // 
            this.btnAI_ShowDetails.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAI_ShowDetails.Location = new System.Drawing.Point(944, 262);
            this.btnAI_ShowDetails.Name = "btnAI_ShowDetails";
            this.btnAI_ShowDetails.Size = new System.Drawing.Size(112, 35);
            this.btnAI_ShowDetails.TabIndex = 15;
            this.btnAI_ShowDetails.Text = "Show Details";
            this.btnAI_ShowDetails.UseVisualStyleBackColor = true;
            this.btnAI_ShowDetails.Visible = false;
            this.btnAI_ShowDetails.Click += new System.EventHandler(this.btnAI_ShowDetails_Click);
            // 
            // btnAI_Delete
            // 
            this.btnAI_Delete.BackColor = System.Drawing.Color.Firebrick;
            this.btnAI_Delete.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAI_Delete.Location = new System.Drawing.Point(513, 110);
            this.btnAI_Delete.Name = "btnAI_Delete";
            this.btnAI_Delete.Size = new System.Drawing.Size(143, 52);
            this.btnAI_Delete.TabIndex = 16;
            this.btnAI_Delete.Text = "Delete";
            this.btnAI_Delete.UseVisualStyleBackColor = false;
            this.btnAI_Delete.Click += new System.EventHandler(this.btnAI_Delete_Click);
            // 
            // btnAI_Clear
            // 
            this.btnAI_Clear.BackColor = System.Drawing.Color.Gray;
            this.btnAI_Clear.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAI_Clear.Location = new System.Drawing.Point(513, 192);
            this.btnAI_Clear.Name = "btnAI_Clear";
            this.btnAI_Clear.Size = new System.Drawing.Size(143, 52);
            this.btnAI_Clear.TabIndex = 17;
            this.btnAI_Clear.Text = "Clear";
            this.btnAI_Clear.UseVisualStyleBackColor = false;
            this.btnAI_Clear.Click += new System.EventHandler(this.btnAI_Clear_Click);
            // 
            // txtAI_Search
            // 
            this.txtAI_Search.Location = new System.Drawing.Point(390, 271);
            this.txtAI_Search.Name = "txtAI_Search";
            this.txtAI_Search.Size = new System.Drawing.Size(392, 26);
            this.txtAI_Search.TabIndex = 19;
            this.txtAI_Search.TextChanged += new System.EventHandler(this.txtAI_Search_TextChanged);
            // 
            // lblAcID
            // 
            this.lblAcID.AutoSize = true;
            this.lblAcID.BackColor = System.Drawing.SystemColors.Control;
            this.lblAcID.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAcID.Location = new System.Drawing.Point(29, 33);
            this.lblAcID.Name = "lblAcID";
            this.lblAcID.Size = new System.Drawing.Size(105, 23);
            this.lblAcID.TabIndex = 20;
            this.lblAcID.Text = "Account ID";
            // 
            // lblAI_Balance
            // 
            this.lblAI_Balance.AutoSize = true;
            this.lblAI_Balance.BackColor = System.Drawing.SystemColors.Control;
            this.lblAI_Balance.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAI_Balance.Location = new System.Drawing.Point(32, 221);
            this.lblAI_Balance.Name = "lblAI_Balance";
            this.lblAI_Balance.Size = new System.Drawing.Size(77, 23);
            this.lblAI_Balance.TabIndex = 21;
            this.lblAI_Balance.Text = "Balance";
            // 
            // lblAI_Type
            // 
            this.lblAI_Type.AutoSize = true;
            this.lblAI_Type.BackColor = System.Drawing.SystemColors.Control;
            this.lblAI_Type.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAI_Type.Location = new System.Drawing.Point(29, 125);
            this.lblAI_Type.Name = "lblAI_Type";
            this.lblAI_Type.Size = new System.Drawing.Size(126, 23);
            this.lblAI_Type.TabIndex = 22;
            this.lblAI_Type.Text = "Account Type";
            // 
            // lblAI_CID
            // 
            this.lblAI_CID.AutoSize = true;
            this.lblAI_CID.BackColor = System.Drawing.SystemColors.Control;
            this.lblAI_CID.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAI_CID.Location = new System.Drawing.Point(29, 80);
            this.lblAI_CID.Name = "lblAI_CID";
            this.lblAI_CID.Size = new System.Drawing.Size(118, 23);
            this.lblAI_CID.TabIndex = 23;
            this.lblAI_CID.Text = "Customer ID";
            // 
            // lblAI_Search
            // 
            this.lblAI_Search.AutoSize = true;
            this.lblAI_Search.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAI_Search.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblAI_Search.Location = new System.Drawing.Point(301, 274);
            this.lblAI_Search.Name = "lblAI_Search";
            this.lblAI_Search.Size = new System.Drawing.Size(68, 23);
            this.lblAI_Search.TabIndex = 25;
            this.lblAI_Search.Text = "Search";
            // 
            // lblAI_Status
            // 
            this.lblAI_Status.AutoSize = true;
            this.lblAI_Status.BackColor = System.Drawing.SystemColors.Control;
            this.lblAI_Status.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAI_Status.Location = new System.Drawing.Point(32, 172);
            this.lblAI_Status.Name = "lblAI_Status";
            this.lblAI_Status.Size = new System.Drawing.Size(63, 23);
            this.lblAI_Status.TabIndex = 27;
            this.lblAI_Status.Text = "Status";
            // 
            // btnAI_Back
            // 
            this.btnAI_Back.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAI_Back.Location = new System.Drawing.Point(12, 551);
            this.btnAI_Back.Name = "btnAI_Back";
            this.btnAI_Back.Size = new System.Drawing.Size(126, 46);
            this.btnAI_Back.TabIndex = 28;
            this.btnAI_Back.Text = "BACK";
            this.btnAI_Back.UseVisualStyleBackColor = true;
            this.btnAI_Back.Click += new System.EventHandler(this.btnAI_Back_Click);
            // 
            // btnAI_Logout
            // 
            this.btnAI_Logout.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAI_Logout.Location = new System.Drawing.Point(995, 551);
            this.btnAI_Logout.Name = "btnAI_Logout";
            this.btnAI_Logout.Size = new System.Drawing.Size(126, 46);
            this.btnAI_Logout.TabIndex = 29;
            this.btnAI_Logout.Text = "LOGOUT";
            this.btnAI_Logout.UseVisualStyleBackColor = true;
            this.btnAI_Logout.Click += new System.EventHandler(this.btnAI_Logout_Click);
            // 
            // dgvAccount
            // 
            this.dgvAccount.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAccount.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.AccountID,
            this.CustomerID,
            this.AccountType,
            this.Balance,
            this.AStatus,
            this.OpenDate,
            this.LastInterestApplied,
            this.EmployeeID});
            this.dgvAccount.Location = new System.Drawing.Point(12, 309);
            this.dgvAccount.Name = "dgvAccount";
            this.dgvAccount.RowHeadersWidth = 62;
            this.dgvAccount.RowTemplate.Height = 28;
            this.dgvAccount.Size = new System.Drawing.Size(1109, 236);
            this.dgvAccount.TabIndex = 30;
            this.dgvAccount.DoubleClick += new System.EventHandler(this.dgvAccount_DoubleClick);
            // 
            // AccountID
            // 
            this.AccountID.DataPropertyName = "AccountID";
            this.AccountID.HeaderText = "Account ID";
            this.AccountID.MinimumWidth = 8;
            this.AccountID.Name = "AccountID";
            this.AccountID.Width = 150;
            // 
            // CustomerID
            // 
            this.CustomerID.DataPropertyName = "CustomerID";
            this.CustomerID.HeaderText = "Customer ID";
            this.CustomerID.MinimumWidth = 8;
            this.CustomerID.Name = "CustomerID";
            this.CustomerID.Width = 150;
            // 
            // AccountType
            // 
            this.AccountType.DataPropertyName = "AccountType";
            this.AccountType.HeaderText = "Account Type";
            this.AccountType.MinimumWidth = 8;
            this.AccountType.Name = "AccountType";
            this.AccountType.Width = 150;
            // 
            // Balance
            // 
            this.Balance.DataPropertyName = "Balance";
            this.Balance.HeaderText = "Balance";
            this.Balance.MinimumWidth = 8;
            this.Balance.Name = "Balance";
            this.Balance.Width = 150;
            // 
            // AStatus
            // 
            this.AStatus.DataPropertyName = "AStatus";
            this.AStatus.HeaderText = "Status";
            this.AStatus.MinimumWidth = 8;
            this.AStatus.Name = "AStatus";
            this.AStatus.Width = 150;
            // 
            // OpenDate
            // 
            this.OpenDate.DataPropertyName = "OpenDate";
            this.OpenDate.HeaderText = "Open Date";
            this.OpenDate.MinimumWidth = 8;
            this.OpenDate.Name = "OpenDate";
            this.OpenDate.Width = 150;
            // 
            // LastInterestApplied
            // 
            this.LastInterestApplied.DataPropertyName = "LastInterestApplied";
            this.LastInterestApplied.HeaderText = "Last Interest Applied";
            this.LastInterestApplied.MinimumWidth = 8;
            this.LastInterestApplied.Name = "LastInterestApplied";
            this.LastInterestApplied.Width = 150;
            // 
            // EmployeeID
            // 
            this.EmployeeID.DataPropertyName = "EmployeeID";
            this.EmployeeID.HeaderText = "Employee ID";
            this.EmployeeID.MinimumWidth = 8;
            this.EmployeeID.Name = "EmployeeID";
            this.EmployeeID.Width = 150;
            // 
            // comboBoxAI_Type
            // 
            this.comboBoxAI_Type.FormattingEnabled = true;
            this.comboBoxAI_Type.Items.AddRange(new object[] {
            "Saving",
            "Current"});
            this.comboBoxAI_Type.Location = new System.Drawing.Point(179, 125);
            this.comboBoxAI_Type.Name = "comboBoxAI_Type";
            this.comboBoxAI_Type.Size = new System.Drawing.Size(209, 28);
            this.comboBoxAI_Type.TabIndex = 31;
            // 
            // comboBoxAI_Status
            // 
            this.comboBoxAI_Status.FormattingEnabled = true;
            this.comboBoxAI_Status.Items.AddRange(new object[] {
            "Active",
            "Inactive",
            "Closed"});
            this.comboBoxAI_Status.Location = new System.Drawing.Point(179, 172);
            this.comboBoxAI_Status.Name = "comboBoxAI_Status";
            this.comboBoxAI_Status.Size = new System.Drawing.Size(209, 28);
            this.comboBoxAI_Status.TabIndex = 32;
            // 
            // txtAIDeposit
            // 
            this.txtAIDeposit.Location = new System.Drawing.Point(23, 110);
            this.txtAIDeposit.Name = "txtAIDeposit";
            this.txtAIDeposit.Size = new System.Drawing.Size(150, 26);
            this.txtAIDeposit.TabIndex = 33;
            this.txtAIDeposit.Visible = false;
            // 
            // txtAIWithdraw
            // 
            this.txtAIWithdraw.Location = new System.Drawing.Point(205, 110);
            this.txtAIWithdraw.Name = "txtAIWithdraw";
            this.txtAIWithdraw.Size = new System.Drawing.Size(150, 26);
            this.txtAIWithdraw.TabIndex = 36;
            this.txtAIWithdraw.Visible = false;
            // 
            // btnAIDeposit
            // 
            this.btnAIDeposit.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAIDeposit.Location = new System.Drawing.Point(38, 151);
            this.btnAIDeposit.Name = "btnAIDeposit";
            this.btnAIDeposit.Size = new System.Drawing.Size(117, 32);
            this.btnAIDeposit.TabIndex = 37;
            this.btnAIDeposit.Text = "Deposit";
            this.btnAIDeposit.UseVisualStyleBackColor = true;
            this.btnAIDeposit.Visible = false;
            this.btnAIDeposit.Click += new System.EventHandler(this.btnAIDeposit_Click);
            // 
            // btnAIWithdraw
            // 
            this.btnAIWithdraw.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAIWithdraw.Location = new System.Drawing.Point(228, 151);
            this.btnAIWithdraw.Name = "btnAIWithdraw";
            this.btnAIWithdraw.Size = new System.Drawing.Size(117, 32);
            this.btnAIWithdraw.TabIndex = 38;
            this.btnAIWithdraw.Text = "Withdraw";
            this.btnAIWithdraw.UseVisualStyleBackColor = true;
            this.btnAIWithdraw.Visible = false;
            this.btnAIWithdraw.Click += new System.EventHandler(this.btnAIWithdraw_Click);
            // 
            // lblAITransaction
            // 
            this.lblAITransaction.AutoSize = true;
            this.lblAITransaction.BackColor = System.Drawing.Color.Transparent;
            this.lblAITransaction.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAITransaction.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAITransaction.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblAITransaction.Location = new System.Drawing.Point(113, 47);
            this.lblAITransaction.Name = "lblAITransaction";
            this.lblAITransaction.Size = new System.Drawing.Size(158, 34);
            this.lblAITransaction.TabIndex = 39;
            this.lblAITransaction.Text = "Transaction";
            this.lblAITransaction.Visible = false;
            // 
            // panelTransaction
            // 
            this.panelTransaction.BackColor = System.Drawing.Color.RosyBrown;
            this.panelTransaction.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTransaction.Controls.Add(this.txtAIDeposit);
            this.panelTransaction.Controls.Add(this.txtAIWithdraw);
            this.panelTransaction.Controls.Add(this.btnAIWithdraw);
            this.panelTransaction.Controls.Add(this.lblAITransaction);
            this.panelTransaction.Controls.Add(this.btnAIDeposit);
            this.panelTransaction.Location = new System.Drawing.Point(742, 12);
            this.panelTransaction.Name = "panelTransaction";
            this.panelTransaction.Size = new System.Drawing.Size(379, 253);
            this.panelTransaction.TabIndex = 40;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(410, 253);
            this.panel1.TabIndex = 41;
            // 
            // AccountInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(1133, 609);
            this.Controls.Add(this.comboBoxAI_Status);
            this.Controls.Add(this.comboBoxAI_Type);
            this.Controls.Add(this.dgvAccount);
            this.Controls.Add(this.btnAI_Logout);
            this.Controls.Add(this.btnAI_Back);
            this.Controls.Add(this.lblAI_Status);
            this.Controls.Add(this.lblAI_Search);
            this.Controls.Add(this.lblAI_CID);
            this.Controls.Add(this.lblAI_Type);
            this.Controls.Add(this.lblAI_Balance);
            this.Controls.Add(this.lblAcID);
            this.Controls.Add(this.txtAI_Search);
            this.Controls.Add(this.btnAI_Clear);
            this.Controls.Add(this.btnAI_Delete);
            this.Controls.Add(this.btnAI_ShowDetails);
            this.Controls.Add(this.btnAI_Save);
            this.Controls.Add(this.txtAI_Balance);
            this.Controls.Add(this.txtAI_CID);
            this.Controls.Add(this.txtAcID);
            this.Controls.Add(this.panelTransaction);
            this.Controls.Add(this.panel1);
            this.Name = "AccountInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AccountInfo";
            this.Load += new System.EventHandler(this.AccountInfo_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccount)).EndInit();
            this.panelTransaction.ResumeLayout(false);
            this.panelTransaction.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtAcID;
        private System.Windows.Forms.TextBox txtAI_CID;
        private System.Windows.Forms.TextBox txtAI_Balance;
        private System.Windows.Forms.Button btnAI_Save;
        private System.Windows.Forms.Button btnAI_ShowDetails;
        private System.Windows.Forms.Button btnAI_Delete;
        private System.Windows.Forms.Button btnAI_Clear;
        private System.Windows.Forms.TextBox txtAI_Search;
        private System.Windows.Forms.Label lblAcID;
        private System.Windows.Forms.Label lblAI_Balance;
        private System.Windows.Forms.Label lblAI_Type;
        private System.Windows.Forms.Label lblAI_CID;
        private System.Windows.Forms.Label lblAI_Search;
        private System.Windows.Forms.Label lblAI_Status;
        private System.Windows.Forms.Button btnAI_Back;
        private System.Windows.Forms.Button btnAI_Logout;
        private System.Windows.Forms.DataGridView dgvAccount;
        private System.Windows.Forms.ComboBox comboBoxAI_Type;
        private System.Windows.Forms.ComboBox comboBoxAI_Status;
        private System.Windows.Forms.TextBox txtAIDeposit;
        private System.Windows.Forms.TextBox txtAIWithdraw;
        private System.Windows.Forms.Button btnAIDeposit;
        private System.Windows.Forms.Button btnAIWithdraw;
        private System.Windows.Forms.Label lblAITransaction;
        private System.Windows.Forms.DataGridViewTextBoxColumn AccountID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerID;
        private System.Windows.Forms.DataGridViewTextBoxColumn AccountType;
        private System.Windows.Forms.DataGridViewTextBoxColumn Balance;
        private System.Windows.Forms.DataGridViewTextBoxColumn AStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn OpenDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn LastInterestApplied;
        private System.Windows.Forms.DataGridViewTextBoxColumn EmployeeID;
        private System.Windows.Forms.Panel panelTransaction;
        private System.Windows.Forms.Panel panel1;
    }
}