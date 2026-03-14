namespace WindowsFormsApp1
{
    public partial class AccountManager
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelAccountManager = new System.Windows.Forms.Panel();
            this.txtAM_Balance = new System.Windows.Forms.TextBox();
            this.cmbAM_Status = new System.Windows.Forms.ComboBox();
            this.txtAM_Account_ID = new System.Windows.Forms.TextBox();
            this.cmbAM_Type = new System.Windows.Forms.ComboBox();
            this.txtAM_OpenDate = new System.Windows.Forms.TextBox();
            this.lblAM_AID = new System.Windows.Forms.Label();
            this.lblAM_Status = new System.Windows.Forms.Label();
            this.lblAM_Type = new System.Windows.Forms.Label();
            this.lblAM_Balance = new System.Windows.Forms.Label();
            this.lblAM_OpenDate = new System.Windows.Forms.Label();
            this.txtAM_Customer_ID = new System.Windows.Forms.TextBox();
            this.lblAM_CID = new System.Windows.Forms.Label();
            this.btnAM_Clear = new System.Windows.Forms.Button();
            this.btnAM_Generate = new System.Windows.Forms.Button();
            this.lblAM_Search = new System.Windows.Forms.Label();
            this.txtAM_Search = new System.Windows.Forms.TextBox();
            this.btnAM_Search = new System.Windows.Forms.Button();
            this.dgvAM_Account = new System.Windows.Forms.DataGridView();
            this.AccountID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AccountType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Balance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OpenDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAM_LogOut = new System.Windows.Forms.Button();
            this.panel_AM_Transaction = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnAM_Withdraw = new System.Windows.Forms.Button();
            this.txtAM_Withdraw_Amount = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAM_AccNo_Withdraw = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panelAM_Diposit = new System.Windows.Forms.Panel();
            this.btnAM_Deposit = new System.Windows.Forms.Button();
            this.txtAM_Deposit_Amount = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAM_AccNo_Deposit = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAM_Transaction = new System.Windows.Forms.Button();
            this.btnAM_Save = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblAMWelcome = new System.Windows.Forms.Label();
            this.panelAccountManager.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAM_Account)).BeginInit();
            this.panel_AM_Transaction.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panelAM_Diposit.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelAccountManager
            // 
            this.panelAccountManager.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.panelAccountManager.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panelAccountManager.Controls.Add(this.txtAM_Balance);
            this.panelAccountManager.Controls.Add(this.cmbAM_Status);
            this.panelAccountManager.Controls.Add(this.txtAM_Account_ID);
            this.panelAccountManager.Controls.Add(this.cmbAM_Type);
            this.panelAccountManager.Controls.Add(this.txtAM_OpenDate);
            this.panelAccountManager.Controls.Add(this.lblAM_AID);
            this.panelAccountManager.Controls.Add(this.lblAM_Status);
            this.panelAccountManager.Controls.Add(this.lblAM_Type);
            this.panelAccountManager.Controls.Add(this.lblAM_Balance);
            this.panelAccountManager.Controls.Add(this.lblAM_OpenDate);
            this.panelAccountManager.Location = new System.Drawing.Point(12, 92);
            this.panelAccountManager.Name = "panelAccountManager";
            this.panelAccountManager.Size = new System.Drawing.Size(403, 291);
            this.panelAccountManager.TabIndex = 34;
            this.panelAccountManager.Paint += new System.Windows.Forms.PaintEventHandler(this.panelAccountManager_Paint);
            // 
            // txtAM_Balance
            // 
            this.txtAM_Balance.Location = new System.Drawing.Point(141, 167);
            this.txtAM_Balance.Name = "txtAM_Balance";
            this.txtAM_Balance.ReadOnly = true;
            this.txtAM_Balance.Size = new System.Drawing.Size(245, 28);
            this.txtAM_Balance.TabIndex = 13;
            this.txtAM_Balance.Visible = false;
            // 
            // cmbAM_Status
            // 
            this.cmbAM_Status.FormattingEnabled = true;
            this.cmbAM_Status.Items.AddRange(new object[] {
            "Active",
            "Inactive",
            "Closed"});
            this.cmbAM_Status.Location = new System.Drawing.Point(141, 117);
            this.cmbAM_Status.Name = "cmbAM_Status";
            this.cmbAM_Status.Size = new System.Drawing.Size(245, 28);
            this.cmbAM_Status.TabIndex = 32;
            // 
            // txtAM_Account_ID
            // 
            this.txtAM_Account_ID.Location = new System.Drawing.Point(141, 15);
            this.txtAM_Account_ID.Name = "txtAM_Account_ID";
            this.txtAM_Account_ID.ReadOnly = true;
            this.txtAM_Account_ID.Size = new System.Drawing.Size(245, 28);
            this.txtAM_Account_ID.TabIndex = 3;
            // 
            // cmbAM_Type
            // 
            this.cmbAM_Type.FormattingEnabled = true;
            this.cmbAM_Type.Items.AddRange(new object[] {
            "Saving",
            "Current"});
            this.cmbAM_Type.Location = new System.Drawing.Point(141, 65);
            this.cmbAM_Type.Name = "cmbAM_Type";
            this.cmbAM_Type.Size = new System.Drawing.Size(245, 28);
            this.cmbAM_Type.TabIndex = 31;
            // 
            // txtAM_OpenDate
            // 
            this.txtAM_OpenDate.Location = new System.Drawing.Point(141, 216);
            this.txtAM_OpenDate.Name = "txtAM_OpenDate";
            this.txtAM_OpenDate.ReadOnly = true;
            this.txtAM_OpenDate.Size = new System.Drawing.Size(245, 28);
            this.txtAM_OpenDate.TabIndex = 11;
            this.txtAM_OpenDate.Text = "dd-mm-yyyy";
            this.txtAM_OpenDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAM_OpenDate.Visible = false;
            // 
            // lblAM_AID
            // 
            this.lblAM_AID.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.lblAM_AID.AutoSize = true;
            this.lblAM_AID.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAM_AID.ForeColor = System.Drawing.Color.Transparent;
            this.lblAM_AID.Location = new System.Drawing.Point(8, 16);
            this.lblAM_AID.Name = "lblAM_AID";
            this.lblAM_AID.Size = new System.Drawing.Size(105, 23);
            this.lblAM_AID.TabIndex = 20;
            this.lblAM_AID.Text = "Account ID";
            // 
            // lblAM_Status
            // 
            this.lblAM_Status.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.lblAM_Status.AutoSize = true;
            this.lblAM_Status.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAM_Status.ForeColor = System.Drawing.Color.Transparent;
            this.lblAM_Status.Location = new System.Drawing.Point(8, 115);
            this.lblAM_Status.Name = "lblAM_Status";
            this.lblAM_Status.Size = new System.Drawing.Size(63, 23);
            this.lblAM_Status.TabIndex = 27;
            this.lblAM_Status.Text = "Status";
            // 
            // lblAM_Type
            // 
            this.lblAM_Type.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.lblAM_Type.AutoSize = true;
            this.lblAM_Type.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAM_Type.ForeColor = System.Drawing.Color.Transparent;
            this.lblAM_Type.Location = new System.Drawing.Point(8, 66);
            this.lblAM_Type.Name = "lblAM_Type";
            this.lblAM_Type.Size = new System.Drawing.Size(126, 23);
            this.lblAM_Type.TabIndex = 22;
            this.lblAM_Type.Text = "Account Type";
            // 
            // lblAM_Balance
            // 
            this.lblAM_Balance.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.lblAM_Balance.AutoSize = true;
            this.lblAM_Balance.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAM_Balance.ForeColor = System.Drawing.Color.Transparent;
            this.lblAM_Balance.Location = new System.Drawing.Point(8, 167);
            this.lblAM_Balance.Name = "lblAM_Balance";
            this.lblAM_Balance.Size = new System.Drawing.Size(77, 23);
            this.lblAM_Balance.TabIndex = 21;
            this.lblAM_Balance.Text = "Balance";
            this.lblAM_Balance.Visible = false;
            // 
            // lblAM_OpenDate
            // 
            this.lblAM_OpenDate.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.lblAM_OpenDate.AutoSize = true;
            this.lblAM_OpenDate.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAM_OpenDate.ForeColor = System.Drawing.Color.Transparent;
            this.lblAM_OpenDate.Location = new System.Drawing.Point(8, 217);
            this.lblAM_OpenDate.Name = "lblAM_OpenDate";
            this.lblAM_OpenDate.Size = new System.Drawing.Size(102, 23);
            this.lblAM_OpenDate.TabIndex = 26;
            this.lblAM_OpenDate.Text = "Open Date";
            this.lblAM_OpenDate.Visible = false;
            // 
            // txtAM_Customer_ID
            // 
            this.txtAM_Customer_ID.Location = new System.Drawing.Point(7, 40);
            this.txtAM_Customer_ID.Name = "txtAM_Customer_ID";
            this.txtAM_Customer_ID.Size = new System.Drawing.Size(217, 28);
            this.txtAM_Customer_ID.TabIndex = 9;
            // 
            // lblAM_CID
            // 
            this.lblAM_CID.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.lblAM_CID.AutoSize = true;
            this.lblAM_CID.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAM_CID.ForeColor = System.Drawing.Color.Transparent;
            this.lblAM_CID.Location = new System.Drawing.Point(3, 14);
            this.lblAM_CID.Name = "lblAM_CID";
            this.lblAM_CID.Size = new System.Drawing.Size(118, 23);
            this.lblAM_CID.TabIndex = 23;
            this.lblAM_CID.Text = "Customer ID";
            // 
            // btnAM_Clear
            // 
            this.btnAM_Clear.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAM_Clear.Location = new System.Drawing.Point(268, 405);
            this.btnAM_Clear.Name = "btnAM_Clear";
            this.btnAM_Clear.Size = new System.Drawing.Size(118, 35);
            this.btnAM_Clear.TabIndex = 36;
            this.btnAM_Clear.Text = "Clear";
            this.btnAM_Clear.UseVisualStyleBackColor = true;
            this.btnAM_Clear.Click += new System.EventHandler(this.btnAM_Clear_Click);
            // 
            // btnAM_Generate
            // 
            this.btnAM_Generate.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAM_Generate.Location = new System.Drawing.Point(57, 93);
            this.btnAM_Generate.Name = "btnAM_Generate";
            this.btnAM_Generate.Size = new System.Drawing.Size(109, 33);
            this.btnAM_Generate.TabIndex = 35;
            this.btnAM_Generate.Text = "Generate";
            this.btnAM_Generate.UseVisualStyleBackColor = true;
            this.btnAM_Generate.Click += new System.EventHandler(this.btnAM_Generate_Click);
            // 
            // lblAM_Search
            // 
            this.lblAM_Search.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.lblAM_Search.AutoSize = true;
            this.lblAM_Search.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAM_Search.ForeColor = System.Drawing.Color.Transparent;
            this.lblAM_Search.Location = new System.Drawing.Point(84, 51);
            this.lblAM_Search.Name = "lblAM_Search";
            this.lblAM_Search.Size = new System.Drawing.Size(68, 23);
            this.lblAM_Search.TabIndex = 39;
            this.lblAM_Search.Text = "Search";
            // 
            // txtAM_Search
            // 
            this.txtAM_Search.Location = new System.Drawing.Point(168, 51);
            this.txtAM_Search.Name = "txtAM_Search";
            this.txtAM_Search.Size = new System.Drawing.Size(436, 28);
            this.txtAM_Search.TabIndex = 38;
            // 
            // btnAM_Search
            // 
            this.btnAM_Search.FlatAppearance.BorderColor = System.Drawing.Color.Teal;
            this.btnAM_Search.FlatAppearance.BorderSize = 0;
            this.btnAM_Search.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAM_Search.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAM_Search.Location = new System.Drawing.Point(589, 46);
            this.btnAM_Search.Name = "btnAM_Search";
            this.btnAM_Search.Size = new System.Drawing.Size(84, 40);
            this.btnAM_Search.TabIndex = 37;
            this.btnAM_Search.Text = "search";
            this.btnAM_Search.UseVisualStyleBackColor = true;
            this.btnAM_Search.Click += new System.EventHandler(this.btnAM_Search_Click);
            // 
            // dgvAM_Account
            // 
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.DarkCyan;
            this.dgvAM_Account.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAM_Account.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvAM_Account.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAM_Account.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.AccountID,
            this.CustomerID,
            this.AccountType,
            this.Balance,
            this.AStatus,
            this.OpenDate});
            this.dgvAM_Account.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dgvAM_Account.Location = new System.Drawing.Point(0, 458);
            this.dgvAM_Account.Name = "dgvAM_Account";
            this.dgvAM_Account.RowHeadersWidth = 62;
            this.dgvAM_Account.RowTemplate.Height = 28;
            this.dgvAM_Account.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.dgvAM_Account.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAM_Account.Size = new System.Drawing.Size(997, 227);
            this.dgvAM_Account.TabIndex = 40;
            this.dgvAM_Account.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAM_Account_CellContentClick);
            // 
            // AccountID
            // 
            this.AccountID.DataPropertyName = "AccountID";
            this.AccountID.HeaderText = "Account ID";
            this.AccountID.MinimumWidth = 10;
            this.AccountID.Name = "AccountID";
            this.AccountID.Width = 160;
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
            // btnAM_LogOut
            // 
            this.btnAM_LogOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAM_LogOut.FlatAppearance.BorderColor = System.Drawing.Color.Teal;
            this.btnAM_LogOut.FlatAppearance.BorderSize = 0;
            this.btnAM_LogOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAM_LogOut.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAM_LogOut.Location = new System.Drawing.Point(874, 0);
            this.btnAM_LogOut.Name = "btnAM_LogOut";
            this.btnAM_LogOut.Size = new System.Drawing.Size(123, 46);
            this.btnAM_LogOut.TabIndex = 42;
            this.btnAM_LogOut.Text = "LogOut";
            this.btnAM_LogOut.UseVisualStyleBackColor = true;
            this.btnAM_LogOut.Click += new System.EventHandler(this.btnAM_LogOut_Click);
            // 
            // panel_AM_Transaction
            // 
            this.panel_AM_Transaction.BackColor = System.Drawing.Color.PowderBlue;
            this.panel_AM_Transaction.Controls.Add(this.label5);
            this.panel_AM_Transaction.Controls.Add(this.panel1);
            this.panel_AM_Transaction.Controls.Add(this.panelAM_Diposit);
            this.panel_AM_Transaction.Location = new System.Drawing.Point(657, 52);
            this.panel_AM_Transaction.Name = "panel_AM_Transaction";
            this.panel_AM_Transaction.Size = new System.Drawing.Size(340, 400);
            this.panel_AM_Transaction.TabIndex = 43;
            this.panel_AM_Transaction.Visible = false;
            // 
            // label5
            // 
            this.label5.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DarkRed;
            this.label5.Location = new System.Drawing.Point(85, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(156, 32);
            this.label5.TabIndex = 35;
            this.label5.Text = "Transaction";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.OldLace;
            this.panel1.Controls.Add(this.btnAM_Withdraw);
            this.panel1.Controls.Add(this.txtAM_Withdraw_Amount);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtAM_AccNo_Withdraw);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(3, 227);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(311, 169);
            this.panel1.TabIndex = 1;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnAM_Withdraw
            // 
            this.btnAM_Withdraw.BackColor = System.Drawing.Color.DarkGreen;
            this.btnAM_Withdraw.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAM_Withdraw.ForeColor = System.Drawing.Color.White;
            this.btnAM_Withdraw.Location = new System.Drawing.Point(116, 122);
            this.btnAM_Withdraw.Name = "btnAM_Withdraw";
            this.btnAM_Withdraw.Size = new System.Drawing.Size(116, 34);
            this.btnAM_Withdraw.TabIndex = 42;
            this.btnAM_Withdraw.Text = "Withdraw";
            this.btnAM_Withdraw.UseVisualStyleBackColor = false;
            this.btnAM_Withdraw.Click += new System.EventHandler(this.btnAM_Withdraw_Click);
            // 
            // txtAM_Withdraw_Amount
            // 
            this.txtAM_Withdraw_Amount.ForeColor = System.Drawing.Color.DarkGreen;
            this.txtAM_Withdraw_Amount.Location = new System.Drawing.Point(130, 72);
            this.txtAM_Withdraw_Amount.Name = "txtAM_Withdraw_Amount";
            this.txtAM_Withdraw_Amount.Size = new System.Drawing.Size(148, 28);
            this.txtAM_Withdraw_Amount.TabIndex = 40;
            // 
            // label3
            // 
            this.label3.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkGreen;
            this.label3.Location = new System.Drawing.Point(30, 72);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 23);
            this.label3.TabIndex = 41;
            this.label3.Text = "Amount";
            // 
            // txtAM_AccNo_Withdraw
            // 
            this.txtAM_AccNo_Withdraw.ForeColor = System.Drawing.Color.DarkGreen;
            this.txtAM_AccNo_Withdraw.Location = new System.Drawing.Point(130, 16);
            this.txtAM_AccNo_Withdraw.Name = "txtAM_AccNo_Withdraw";
            this.txtAM_AccNo_Withdraw.Size = new System.Drawing.Size(148, 28);
            this.txtAM_AccNo_Withdraw.TabIndex = 38;
            // 
            // label4
            // 
            this.label4.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkGreen;
            this.label4.Location = new System.Drawing.Point(19, 19);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 20);
            this.label4.TabIndex = 39;
            this.label4.Text = "Account NO";
            // 
            // panelAM_Diposit
            // 
            this.panelAM_Diposit.BackColor = System.Drawing.Color.OldLace;
            this.panelAM_Diposit.Controls.Add(this.btnAM_Deposit);
            this.panelAM_Diposit.Controls.Add(this.txtAM_Deposit_Amount);
            this.panelAM_Diposit.Controls.Add(this.label2);
            this.panelAM_Diposit.Controls.Add(this.txtAM_AccNo_Deposit);
            this.panelAM_Diposit.Controls.Add(this.label1);
            this.panelAM_Diposit.Location = new System.Drawing.Point(3, 52);
            this.panelAM_Diposit.Name = "panelAM_Diposit";
            this.panelAM_Diposit.Size = new System.Drawing.Size(311, 169);
            this.panelAM_Diposit.TabIndex = 0;
            // 
            // btnAM_Deposit
            // 
            this.btnAM_Deposit.BackColor = System.Drawing.Color.DarkGreen;
            this.btnAM_Deposit.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAM_Deposit.ForeColor = System.Drawing.Color.White;
            this.btnAM_Deposit.Location = new System.Drawing.Point(116, 133);
            this.btnAM_Deposit.Name = "btnAM_Deposit";
            this.btnAM_Deposit.Size = new System.Drawing.Size(116, 33);
            this.btnAM_Deposit.TabIndex = 37;
            this.btnAM_Deposit.Text = "Deposit";
            this.btnAM_Deposit.UseVisualStyleBackColor = false;
            this.btnAM_Deposit.Click += new System.EventHandler(this.btnAM_Deposit_Click);
            // 
            // txtAM_Deposit_Amount
            // 
            this.txtAM_Deposit_Amount.ForeColor = System.Drawing.Color.DarkGreen;
            this.txtAM_Deposit_Amount.Location = new System.Drawing.Point(130, 79);
            this.txtAM_Deposit_Amount.Name = "txtAM_Deposit_Amount";
            this.txtAM_Deposit_Amount.Size = new System.Drawing.Size(148, 28);
            this.txtAM_Deposit_Amount.TabIndex = 35;
            // 
            // label2
            // 
            this.label2.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkGreen;
            this.label2.Location = new System.Drawing.Point(30, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 23);
            this.label2.TabIndex = 36;
            this.label2.Text = "Amount";
            // 
            // txtAM_AccNo_Deposit
            // 
            this.txtAM_AccNo_Deposit.ForeColor = System.Drawing.Color.DarkGreen;
            this.txtAM_AccNo_Deposit.Location = new System.Drawing.Point(130, 24);
            this.txtAM_AccNo_Deposit.Name = "txtAM_AccNo_Deposit";
            this.txtAM_AccNo_Deposit.Size = new System.Drawing.Size(148, 28);
            this.txtAM_AccNo_Deposit.TabIndex = 33;
            // 
            // label1
            // 
            this.label1.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkGreen;
            this.label1.Location = new System.Drawing.Point(19, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 20);
            this.label1.TabIndex = 34;
            this.label1.Text = "Account NO";
            // 
            // btnAM_Transaction
            // 
            this.btnAM_Transaction.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAM_Transaction.Location = new System.Drawing.Point(464, 293);
            this.btnAM_Transaction.Name = "btnAM_Transaction";
            this.btnAM_Transaction.Size = new System.Drawing.Size(156, 59);
            this.btnAM_Transaction.TabIndex = 44;
            this.btnAM_Transaction.Text = "Transaction\r\nTAB";
            this.btnAM_Transaction.UseVisualStyleBackColor = true;
            this.btnAM_Transaction.Click += new System.EventHandler(this.btnAM_Transaction_Click);
            // 
            // btnAM_Save
            // 
            this.btnAM_Save.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAM_Save.Location = new System.Drawing.Point(62, 399);
            this.btnAM_Save.Name = "btnAM_Save";
            this.btnAM_Save.Size = new System.Drawing.Size(132, 46);
            this.btnAM_Save.TabIndex = 45;
            this.btnAM_Save.Text = "Save";
            this.btnAM_Save.UseVisualStyleBackColor = true;
            this.btnAM_Save.Click += new System.EventHandler(this.btnAM_Save_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.txtAM_Customer_ID);
            this.panel2.Controls.Add(this.lblAM_CID);
            this.panel2.Controls.Add(this.btnAM_Generate);
            this.panel2.Location = new System.Drawing.Point(418, 92);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(255, 147);
            this.panel2.TabIndex = 46;
            // 
            // lblAMWelcome
            // 
            this.lblAMWelcome.AutoSize = true;
            this.lblAMWelcome.BackColor = System.Drawing.Color.MintCream;
            this.lblAMWelcome.Location = new System.Drawing.Point(339, 14);
            this.lblAMWelcome.Name = "lblAMWelcome";
            this.lblAMWelcome.Size = new System.Drawing.Size(19, 20);
            this.lblAMWelcome.TabIndex = 47;
            this.lblAMWelcome.Text = "  ";
            // 
            // AccountManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(977, 669);
            this.Controls.Add(this.lblAMWelcome);
            this.Controls.Add(this.btnAM_Save);
            this.Controls.Add(this.btnAM_Transaction);
            this.Controls.Add(this.panel_AM_Transaction);
            this.Controls.Add(this.btnAM_LogOut);
            this.Controls.Add(this.dgvAM_Account);
            this.Controls.Add(this.lblAM_Search);
            this.Controls.Add(this.txtAM_Search);
            this.Controls.Add(this.btnAM_Search);
            this.Controls.Add(this.btnAM_Clear);
            this.Controls.Add(this.panelAccountManager);
            this.Controls.Add(this.panel2);
            this.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaximumSize = new System.Drawing.Size(999, 725);
            this.Name = "AccountManager";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Account Manager";
            this.Load += new System.EventHandler(this.AccountManager_Load);
            this.panelAccountManager.ResumeLayout(false);
            this.panelAccountManager.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAM_Account)).EndInit();
            this.panel_AM_Transaction.ResumeLayout(false);
            this.panel_AM_Transaction.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panelAM_Diposit.ResumeLayout(false);
            this.panelAM_Diposit.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelAccountManager;
        private System.Windows.Forms.TextBox txtAM_Balance;
        private System.Windows.Forms.ComboBox cmbAM_Status;
        private System.Windows.Forms.TextBox txtAM_Account_ID;
        private System.Windows.Forms.ComboBox cmbAM_Type;
        private System.Windows.Forms.TextBox txtAM_Customer_ID;
        private System.Windows.Forms.TextBox txtAM_OpenDate;
        private System.Windows.Forms.Label lblAM_AID;
        private System.Windows.Forms.Label lblAM_Balance;
        private System.Windows.Forms.Label lblAM_Status;
        private System.Windows.Forms.Label lblAM_Type;
        private System.Windows.Forms.Label lblAM_OpenDate;
        private System.Windows.Forms.Label lblAM_CID;
        private System.Windows.Forms.Button btnAM_Clear;
        private System.Windows.Forms.Button btnAM_Generate;
        private System.Windows.Forms.Label lblAM_Search;
        private System.Windows.Forms.TextBox txtAM_Search;
        private System.Windows.Forms.Button btnAM_Search;
        private System.Windows.Forms.DataGridView dgvAM_Account;
        private System.Windows.Forms.DataGridViewTextBoxColumn AccountID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerID;
        private System.Windows.Forms.DataGridViewTextBoxColumn AccountType;
        private System.Windows.Forms.DataGridViewTextBoxColumn Balance;
        private System.Windows.Forms.DataGridViewTextBoxColumn AStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn OpenDate;
        private System.Windows.Forms.Button btnAM_LogOut;
        private System.Windows.Forms.Panel panel_AM_Transaction;
        private System.Windows.Forms.Button btnAM_Transaction;
        private System.Windows.Forms.Panel panelAM_Diposit;
        private System.Windows.Forms.TextBox txtAM_Deposit_Amount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtAM_AccNo_Deposit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAM_Deposit;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnAM_Withdraw;
        private System.Windows.Forms.TextBox txtAM_Withdraw_Amount;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAM_AccNo_Withdraw;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnAM_Save;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblAMWelcome;
    }
}

