namespace WindowsFormsApp1
{
    partial class LoanInfo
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
            this.lblLI_LID = new System.Windows.Forms.Label();
            this.txtLI_LID = new System.Windows.Forms.TextBox();
            this.comboBoxLI_Type = new System.Windows.Forms.ComboBox();
            this.btnLI_Logout = new System.Windows.Forms.Button();
            this.btnLI_Back = new System.Windows.Forms.Button();
            this.lblLI_Search = new System.Windows.Forms.Label();
            this.lblLI_End = new System.Windows.Forms.Label();
            this.llblLI_Rate = new System.Windows.Forms.Label();
            this.lblLI_Amount = new System.Windows.Forms.Label();
            this.lblLI_Status = new System.Windows.Forms.Label();
            this.lblLI_Type = new System.Windows.Forms.Label();
            this.lblLI_CID = new System.Windows.Forms.Label();
            this.txtLI_Search = new System.Windows.Forms.TextBox();
            this.txtLI_Rate = new System.Windows.Forms.TextBox();
            this.txtLI_Amount = new System.Windows.Forms.TextBox();
            this.txtLI_CID = new System.Windows.Forms.TextBox();
            this.comboBoxLI_Status = new System.Windows.Forms.ComboBox();
            this.btnLI_Save = new System.Windows.Forms.Button();
            this.btnLI_Delete = new System.Windows.Forms.Button();
            this.btnLI_Clear = new System.Windows.Forms.Button();
            this.btnLI_ShowDetails = new System.Windows.Forms.Button();
            this.dgvLoan = new System.Windows.Forms.DataGridView();
            this.LoanID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LoanType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InterestRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AmountPayable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AmountLeft = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IncomeTex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StartDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EndDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EmployeeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblLIPaid = new System.Windows.Forms.Label();
            this.txtLIPaid = new System.Windows.Forms.TextBox();
            this.lblLITex = new System.Windows.Forms.Label();
            this.comboBoxLITex = new System.Windows.Forms.ComboBox();
            this.dtpLI_End = new System.Windows.Forms.DateTimePicker();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblLIOverDue = new System.Windows.Forms.Label();
            this.lblLIActive = new System.Windows.Forms.Label();
            this.lblLIDueSoon = new System.Windows.Forms.Label();
            this.btnLIOverDue = new System.Windows.Forms.Button();
            this.btnLIDueSoon = new System.Windows.Forms.Button();
            this.btnLILoans = new System.Windows.Forms.Button();
            this.fLPanelFilter = new System.Windows.Forms.FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoan)).BeginInit();
            this.panel1.SuspendLayout();
            this.fLPanelFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblLI_LID
            // 
            this.lblLI_LID.AutoSize = true;
            this.lblLI_LID.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLI_LID.Location = new System.Drawing.Point(21, 20);
            this.lblLI_LID.Name = "lblLI_LID";
            this.lblLI_LID.Size = new System.Drawing.Size(79, 23);
            this.lblLI_LID.TabIndex = 0;
            this.lblLI_LID.Text = "Loan ID";
            // 
            // txtLI_LID
            // 
            this.txtLI_LID.Location = new System.Drawing.Point(173, 79);
            this.txtLI_LID.Name = "txtLI_LID";
            this.txtLI_LID.Size = new System.Drawing.Size(279, 26);
            this.txtLI_LID.TabIndex = 1;
            // 
            // comboBoxLI_Type
            // 
            this.comboBoxLI_Type.FormattingEnabled = true;
            this.comboBoxLI_Type.Items.AddRange(new object[] {
            "Mortage",
            "Vehicle",
            "Personal",
            "Student"});
            this.comboBoxLI_Type.Location = new System.Drawing.Point(173, 158);
            this.comboBoxLI_Type.Name = "comboBoxLI_Type";
            this.comboBoxLI_Type.Size = new System.Drawing.Size(279, 28);
            this.comboBoxLI_Type.TabIndex = 2;
            // 
            // btnLI_Logout
            // 
            this.btnLI_Logout.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLI_Logout.Location = new System.Drawing.Point(1136, 637);
            this.btnLI_Logout.Name = "btnLI_Logout";
            this.btnLI_Logout.Size = new System.Drawing.Size(109, 40);
            this.btnLI_Logout.TabIndex = 3;
            this.btnLI_Logout.Text = "LOGOUT";
            this.btnLI_Logout.UseVisualStyleBackColor = true;
            this.btnLI_Logout.Click += new System.EventHandler(this.btnLI_Logout_Click);
            // 
            // btnLI_Back
            // 
            this.btnLI_Back.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLI_Back.Location = new System.Drawing.Point(12, 637);
            this.btnLI_Back.Name = "btnLI_Back";
            this.btnLI_Back.Size = new System.Drawing.Size(109, 40);
            this.btnLI_Back.TabIndex = 4;
            this.btnLI_Back.Text = "Back";
            this.btnLI_Back.UseVisualStyleBackColor = true;
            this.btnLI_Back.Click += new System.EventHandler(this.btnLI_Back_Click);
            // 
            // lblLI_Search
            // 
            this.lblLI_Search.AutoSize = true;
            this.lblLI_Search.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLI_Search.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblLI_Search.Location = new System.Drawing.Point(307, 25);
            this.lblLI_Search.Name = "lblLI_Search";
            this.lblLI_Search.Size = new System.Drawing.Size(68, 23);
            this.lblLI_Search.TabIndex = 5;
            this.lblLI_Search.Text = "Search";
            // 
            // lblLI_End
            // 
            this.lblLI_End.AutoSize = true;
            this.lblLI_End.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLI_End.Location = new System.Drawing.Point(459, 153);
            this.lblLI_End.Name = "lblLI_End";
            this.lblLI_End.Size = new System.Drawing.Size(89, 23);
            this.lblLI_End.TabIndex = 6;
            this.lblLI_End.Text = "End Date";
            // 
            // llblLI_Rate
            // 
            this.llblLI_Rate.AutoSize = true;
            this.llblLI_Rate.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llblLI_Rate.Location = new System.Drawing.Point(459, 65);
            this.llblLI_Rate.Name = "llblLI_Rate";
            this.llblLI_Rate.Size = new System.Drawing.Size(123, 23);
            this.llblLI_Rate.TabIndex = 8;
            this.llblLI_Rate.Text = "Interest Rate";
            // 
            // lblLI_Amount
            // 
            this.lblLI_Amount.AutoSize = true;
            this.lblLI_Amount.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLI_Amount.Location = new System.Drawing.Point(459, 23);
            this.lblLI_Amount.Name = "lblLI_Amount";
            this.lblLI_Amount.Size = new System.Drawing.Size(76, 23);
            this.lblLI_Amount.TabIndex = 9;
            this.lblLI_Amount.Text = "Amount";
            this.lblLI_Amount.Visible = false;
            // 
            // lblLI_Status
            // 
            this.lblLI_Status.AutoSize = true;
            this.lblLI_Status.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLI_Status.Location = new System.Drawing.Point(21, 158);
            this.lblLI_Status.Name = "lblLI_Status";
            this.lblLI_Status.Size = new System.Drawing.Size(63, 23);
            this.lblLI_Status.TabIndex = 10;
            this.lblLI_Status.Text = "Status";
            // 
            // lblLI_Type
            // 
            this.lblLI_Type.AutoSize = true;
            this.lblLI_Type.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLI_Type.Location = new System.Drawing.Point(21, 106);
            this.lblLI_Type.Name = "lblLI_Type";
            this.lblLI_Type.Size = new System.Drawing.Size(52, 23);
            this.lblLI_Type.TabIndex = 11;
            this.lblLI_Type.Text = "Type";
            // 
            // lblLI_CID
            // 
            this.lblLI_CID.AutoSize = true;
            this.lblLI_CID.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLI_CID.Location = new System.Drawing.Point(21, 60);
            this.lblLI_CID.Name = "lblLI_CID";
            this.lblLI_CID.Size = new System.Drawing.Size(118, 23);
            this.lblLI_CID.TabIndex = 12;
            this.lblLI_CID.Text = "Customer ID";
            this.lblLI_CID.Click += new System.EventHandler(this.lblLI_CID_Click);
            // 
            // txtLI_Search
            // 
            this.txtLI_Search.Location = new System.Drawing.Point(400, 25);
            this.txtLI_Search.Name = "txtLI_Search";
            this.txtLI_Search.Size = new System.Drawing.Size(513, 26);
            this.txtLI_Search.TabIndex = 13;
            this.txtLI_Search.TextChanged += new System.EventHandler(this.txtLI_Search_TextChanged);
            // 
            // txtLI_Rate
            // 
            this.txtLI_Rate.Location = new System.Drawing.Point(613, 119);
            this.txtLI_Rate.Name = "txtLI_Rate";
            this.txtLI_Rate.Size = new System.Drawing.Size(279, 26);
            this.txtLI_Rate.TabIndex = 15;
            // 
            // txtLI_Amount
            // 
            this.txtLI_Amount.Location = new System.Drawing.Point(613, 79);
            this.txtLI_Amount.Name = "txtLI_Amount";
            this.txtLI_Amount.Size = new System.Drawing.Size(279, 26);
            this.txtLI_Amount.TabIndex = 17;
            this.txtLI_Amount.Visible = false;
            // 
            // txtLI_CID
            // 
            this.txtLI_CID.Location = new System.Drawing.Point(173, 117);
            this.txtLI_CID.Name = "txtLI_CID";
            this.txtLI_CID.Size = new System.Drawing.Size(279, 26);
            this.txtLI_CID.TabIndex = 18;
            // 
            // comboBoxLI_Status
            // 
            this.comboBoxLI_Status.FormattingEnabled = true;
            this.comboBoxLI_Status.Items.AddRange(new object[] {
            "Accepted",
            "Pending",
            "Rejected"});
            this.comboBoxLI_Status.Location = new System.Drawing.Point(174, 210);
            this.comboBoxLI_Status.Name = "comboBoxLI_Status";
            this.comboBoxLI_Status.Size = new System.Drawing.Size(278, 28);
            this.comboBoxLI_Status.TabIndex = 19;
            this.comboBoxLI_Status.SelectedIndexChanged += new System.EventHandler(this.comboBoxLI_Status_SelectedIndexChanged);
            // 
            // btnLI_Save
            // 
            this.btnLI_Save.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLI_Save.Location = new System.Drawing.Point(944, 55);
            this.btnLI_Save.Name = "btnLI_Save";
            this.btnLI_Save.Size = new System.Drawing.Size(133, 66);
            this.btnLI_Save.TabIndex = 20;
            this.btnLI_Save.Text = "Save";
            this.btnLI_Save.UseVisualStyleBackColor = true;
            this.btnLI_Save.Click += new System.EventHandler(this.btnLI_Save_Click);
            // 
            // btnLI_Delete
            // 
            this.btnLI_Delete.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLI_Delete.Location = new System.Drawing.Point(1099, 55);
            this.btnLI_Delete.Name = "btnLI_Delete";
            this.btnLI_Delete.Size = new System.Drawing.Size(132, 65);
            this.btnLI_Delete.TabIndex = 21;
            this.btnLI_Delete.Text = "Delete";
            this.btnLI_Delete.UseVisualStyleBackColor = true;
            this.btnLI_Delete.Click += new System.EventHandler(this.btnLI_Delete_Click);
            // 
            // btnLI_Clear
            // 
            this.btnLI_Clear.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLI_Clear.Location = new System.Drawing.Point(944, 171);
            this.btnLI_Clear.Name = "btnLI_Clear";
            this.btnLI_Clear.Size = new System.Drawing.Size(133, 63);
            this.btnLI_Clear.TabIndex = 22;
            this.btnLI_Clear.Text = "Clear";
            this.btnLI_Clear.UseVisualStyleBackColor = true;
            this.btnLI_Clear.Click += new System.EventHandler(this.btnLI_Clear_Click);
            // 
            // btnLI_ShowDetails
            // 
            this.btnLI_ShowDetails.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLI_ShowDetails.Location = new System.Drawing.Point(1099, 171);
            this.btnLI_ShowDetails.Name = "btnLI_ShowDetails";
            this.btnLI_ShowDetails.Size = new System.Drawing.Size(132, 63);
            this.btnLI_ShowDetails.TabIndex = 23;
            this.btnLI_ShowDetails.Text = "Show Details";
            this.btnLI_ShowDetails.UseVisualStyleBackColor = true;
            this.btnLI_ShowDetails.Click += new System.EventHandler(this.btnLI_ShowDetails_Click);
            // 
            // dgvLoan
            // 
            this.dgvLoan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.LoanID,
            this.CustomerID,
            this.LoanType,
            this.LStatus,
            this.Amount,
            this.InterestRate,
            this.AmountPayable,
            this.AmountLeft,
            this.IncomeTex,
            this.StartDate,
            this.EndDate,
            this.EmployeeID});
            this.dgvLoan.Location = new System.Drawing.Point(0, 382);
            this.dgvLoan.MultiSelect = false;
            this.dgvLoan.Name = "dgvLoan";
            this.dgvLoan.RowHeadersWidth = 62;
            this.dgvLoan.RowTemplate.Height = 28;
            this.dgvLoan.Size = new System.Drawing.Size(1257, 249);
            this.dgvLoan.TabIndex = 24;
            this.dgvLoan.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvLoan_CellFormatting);
            this.dgvLoan.DoubleClick += new System.EventHandler(this.dgvLoan_DoubleClick);
            // 
            // LoanID
            // 
            this.LoanID.DataPropertyName = "LoanID";
            this.LoanID.HeaderText = "Loan ID";
            this.LoanID.MinimumWidth = 8;
            this.LoanID.Name = "LoanID";
            this.LoanID.Width = 150;
            // 
            // CustomerID
            // 
            this.CustomerID.DataPropertyName = "CustomerID";
            this.CustomerID.HeaderText = "Customer ID";
            this.CustomerID.MinimumWidth = 8;
            this.CustomerID.Name = "CustomerID";
            this.CustomerID.Width = 150;
            // 
            // LoanType
            // 
            this.LoanType.DataPropertyName = "LoanType";
            this.LoanType.HeaderText = "Loan Type";
            this.LoanType.MinimumWidth = 8;
            this.LoanType.Name = "LoanType";
            this.LoanType.Width = 150;
            // 
            // LStatus
            // 
            this.LStatus.DataPropertyName = "LStatus";
            this.LStatus.HeaderText = "Status";
            this.LStatus.MinimumWidth = 8;
            this.LStatus.Name = "LStatus";
            this.LStatus.Width = 150;
            // 
            // Amount
            // 
            this.Amount.DataPropertyName = "Amount";
            this.Amount.HeaderText = "Amount";
            this.Amount.MinimumWidth = 8;
            this.Amount.Name = "Amount";
            this.Amount.Width = 150;
            // 
            // InterestRate
            // 
            this.InterestRate.DataPropertyName = "InterestRate";
            this.InterestRate.HeaderText = "Interest Rate";
            this.InterestRate.MinimumWidth = 8;
            this.InterestRate.Name = "InterestRate";
            this.InterestRate.Width = 150;
            // 
            // AmountPayable
            // 
            this.AmountPayable.DataPropertyName = "AmountPayable";
            this.AmountPayable.HeaderText = "Total Amount";
            this.AmountPayable.MinimumWidth = 8;
            this.AmountPayable.Name = "AmountPayable";
            this.AmountPayable.Width = 150;
            // 
            // AmountLeft
            // 
            this.AmountLeft.DataPropertyName = "AmountLeft";
            this.AmountLeft.HeaderText = "Payment Left";
            this.AmountLeft.MinimumWidth = 8;
            this.AmountLeft.Name = "AmountLeft";
            this.AmountLeft.Width = 150;
            // 
            // IncomeTex
            // 
            this.IncomeTex.DataPropertyName = "IncomeTex";
            this.IncomeTex.HeaderText = "Income Tex";
            this.IncomeTex.MinimumWidth = 8;
            this.IncomeTex.Name = "IncomeTex";
            this.IncomeTex.Width = 150;
            // 
            // StartDate
            // 
            this.StartDate.DataPropertyName = "StartDate";
            this.StartDate.HeaderText = "Start Date";
            this.StartDate.MinimumWidth = 8;
            this.StartDate.Name = "StartDate";
            this.StartDate.Width = 150;
            // 
            // EndDate
            // 
            this.EndDate.DataPropertyName = "EndDate";
            this.EndDate.HeaderText = "End Date";
            this.EndDate.MinimumWidth = 8;
            this.EndDate.Name = "EndDate";
            this.EndDate.Width = 150;
            // 
            // EmployeeID
            // 
            this.EmployeeID.DataPropertyName = "EmployeeID";
            this.EmployeeID.HeaderText = "Employee ID";
            this.EmployeeID.MinimumWidth = 8;
            this.EmployeeID.Name = "EmployeeID";
            this.EmployeeID.Width = 150;
            // 
            // lblLIPaid
            // 
            this.lblLIPaid.AutoSize = true;
            this.lblLIPaid.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLIPaid.Location = new System.Drawing.Point(459, 20);
            this.lblLIPaid.Name = "lblLIPaid";
            this.lblLIPaid.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblLIPaid.Size = new System.Drawing.Size(118, 23);
            this.lblLIPaid.TabIndex = 25;
            this.lblLIPaid.Text = "Amount Paid";
            this.lblLIPaid.Visible = false;
            // 
            // txtLIPaid
            // 
            this.txtLIPaid.Location = new System.Drawing.Point(613, 79);
            this.txtLIPaid.Name = "txtLIPaid";
            this.txtLIPaid.Size = new System.Drawing.Size(279, 26);
            this.txtLIPaid.TabIndex = 26;
            this.txtLIPaid.Visible = false;
            // 
            // lblLITex
            // 
            this.lblLITex.AutoSize = true;
            this.lblLITex.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLITex.Location = new System.Drawing.Point(459, 111);
            this.lblLITex.Name = "lblLITex";
            this.lblLITex.Size = new System.Drawing.Size(107, 23);
            this.lblLITex.TabIndex = 27;
            this.lblLITex.Text = "Income Tex";
            // 
            // comboBoxLITex
            // 
            this.comboBoxLITex.FormattingEnabled = true;
            this.comboBoxLITex.Items.AddRange(new object[] {
            "Valid",
            "Invalid",
            "Under Verification"});
            this.comboBoxLITex.Location = new System.Drawing.Point(613, 163);
            this.comboBoxLITex.Name = "comboBoxLITex";
            this.comboBoxLITex.Size = new System.Drawing.Size(279, 28);
            this.comboBoxLITex.TabIndex = 28;
            // 
            // dtpLI_End
            // 
            this.dtpLI_End.Location = new System.Drawing.Point(613, 207);
            this.dtpLI_End.Name = "dtpLI_End";
            this.dtpLI_End.ShowCheckBox = true;
            this.dtpLI_End.Size = new System.Drawing.Size(279, 26);
            this.dtpLI_End.TabIndex = 29;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.panel1.Controls.Add(this.lblLI_LID);
            this.panel1.Controls.Add(this.lblLI_CID);
            this.panel1.Controls.Add(this.lblLITex);
            this.panel1.Controls.Add(this.lblLI_Type);
            this.panel1.Controls.Add(this.lblLI_Status);
            this.panel1.Controls.Add(this.lblLIPaid);
            this.panel1.Controls.Add(this.lblLI_Amount);
            this.panel1.Controls.Add(this.llblLI_Rate);
            this.panel1.Controls.Add(this.lblLI_End);
            this.panel1.Location = new System.Drawing.Point(23, 57);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(890, 209);
            this.panel1.TabIndex = 30;
            // 
            // lblLIOverDue
            // 
            this.lblLIOverDue.AutoSize = true;
            this.lblLIOverDue.BackColor = System.Drawing.Color.IndianRed;
            this.lblLIOverDue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLIOverDue.Location = new System.Drawing.Point(116, 287);
            this.lblLIOverDue.Name = "lblLIOverDue";
            this.lblLIOverDue.Size = new System.Drawing.Size(18, 25);
            this.lblLIOverDue.TabIndex = 31;
            this.lblLIOverDue.Text = " ";
            // 
            // lblLIActive
            // 
            this.lblLIActive.AutoSize = true;
            this.lblLIActive.BackColor = System.Drawing.Color.DarkGray;
            this.lblLIActive.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLIActive.Location = new System.Drawing.Point(965, 287);
            this.lblLIActive.Name = "lblLIActive";
            this.lblLIActive.Size = new System.Drawing.Size(18, 25);
            this.lblLIActive.TabIndex = 32;
            this.lblLIActive.Text = " ";
            // 
            // lblLIDueSoon
            // 
            this.lblLIDueSoon.AutoSize = true;
            this.lblLIDueSoon.BackColor = System.Drawing.Color.Gold;
            this.lblLIDueSoon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLIDueSoon.Location = new System.Drawing.Point(520, 287);
            this.lblLIDueSoon.Name = "lblLIDueSoon";
            this.lblLIDueSoon.Size = new System.Drawing.Size(18, 25);
            this.lblLIDueSoon.TabIndex = 33;
            this.lblLIDueSoon.Text = " ";
            // 
            // btnLIOverDue
            // 
            this.btnLIOverDue.BackColor = System.Drawing.Color.IndianRed;
            this.btnLIOverDue.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLIOverDue.Location = new System.Drawing.Point(3, 3);
            this.btnLIOverDue.Name = "btnLIOverDue";
            this.btnLIOverDue.Size = new System.Drawing.Size(109, 40);
            this.btnLIOverDue.TabIndex = 34;
            this.btnLIOverDue.Text = "OverDue";
            this.btnLIOverDue.UseVisualStyleBackColor = false;
            this.btnLIOverDue.Click += new System.EventHandler(this.btnLIOverDue_Click);
            // 
            // btnLIDueSoon
            // 
            this.btnLIDueSoon.BackColor = System.Drawing.Color.Gold;
            this.btnLIDueSoon.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLIDueSoon.Location = new System.Drawing.Point(118, 3);
            this.btnLIDueSoon.Name = "btnLIDueSoon";
            this.btnLIDueSoon.Size = new System.Drawing.Size(109, 40);
            this.btnLIDueSoon.TabIndex = 35;
            this.btnLIDueSoon.Text = "Due Soon";
            this.btnLIDueSoon.UseVisualStyleBackColor = false;
            this.btnLIDueSoon.Click += new System.EventHandler(this.btnLIDueSoon_Click);
            // 
            // btnLILoans
            // 
            this.btnLILoans.BackColor = System.Drawing.Color.DarkGray;
            this.btnLILoans.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLILoans.Location = new System.Drawing.Point(233, 3);
            this.btnLILoans.Name = "btnLILoans";
            this.btnLILoans.Size = new System.Drawing.Size(109, 40);
            this.btnLILoans.TabIndex = 36;
            this.btnLILoans.Text = "All Loans";
            this.btnLILoans.UseVisualStyleBackColor = false;
            this.btnLILoans.Click += new System.EventHandler(this.btnLILoans_Click);
            // 
            // fLPanelFilter
            // 
            this.fLPanelFilter.BackColor = System.Drawing.Color.LemonChiffon;
            this.fLPanelFilter.Controls.Add(this.btnLIOverDue);
            this.fLPanelFilter.Controls.Add(this.btnLIDueSoon);
            this.fLPanelFilter.Controls.Add(this.btnLILoans);
            this.fLPanelFilter.Location = new System.Drawing.Point(457, 320);
            this.fLPanelFilter.Name = "fLPanelFilter";
            this.fLPanelFilter.Size = new System.Drawing.Size(347, 48);
            this.fLPanelFilter.TabIndex = 37;
            // 
            // LoanInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateGray;
            this.ClientSize = new System.Drawing.Size(1257, 689);
            this.Controls.Add(this.lblLIDueSoon);
            this.Controls.Add(this.lblLIActive);
            this.Controls.Add(this.lblLIOverDue);
            this.Controls.Add(this.dtpLI_End);
            this.Controls.Add(this.comboBoxLITex);
            this.Controls.Add(this.txtLIPaid);
            this.Controls.Add(this.dgvLoan);
            this.Controls.Add(this.btnLI_ShowDetails);
            this.Controls.Add(this.btnLI_Clear);
            this.Controls.Add(this.btnLI_Delete);
            this.Controls.Add(this.btnLI_Save);
            this.Controls.Add(this.comboBoxLI_Status);
            this.Controls.Add(this.txtLI_CID);
            this.Controls.Add(this.txtLI_Amount);
            this.Controls.Add(this.txtLI_Rate);
            this.Controls.Add(this.txtLI_Search);
            this.Controls.Add(this.lblLI_Search);
            this.Controls.Add(this.btnLI_Back);
            this.Controls.Add(this.btnLI_Logout);
            this.Controls.Add(this.comboBoxLI_Type);
            this.Controls.Add(this.txtLI_LID);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.fLPanelFilter);
            this.Name = "LoanInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LoanInfo";
            this.Load += new System.EventHandler(this.LoanInfo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoan)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.fLPanelFilter.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLI_LID;
        private System.Windows.Forms.TextBox txtLI_LID;
        private System.Windows.Forms.ComboBox comboBoxLI_Type;
        private System.Windows.Forms.Button btnLI_Logout;
        private System.Windows.Forms.Button btnLI_Back;
        private System.Windows.Forms.Label lblLI_Search;
        private System.Windows.Forms.Label lblLI_End;
        private System.Windows.Forms.Label llblLI_Rate;
        private System.Windows.Forms.Label lblLI_Amount;
        private System.Windows.Forms.Label lblLI_Status;
        private System.Windows.Forms.Label lblLI_Type;
        private System.Windows.Forms.Label lblLI_CID;
        private System.Windows.Forms.TextBox txtLI_Search;
        private System.Windows.Forms.TextBox txtLI_Rate;
        private System.Windows.Forms.TextBox txtLI_Amount;
        private System.Windows.Forms.TextBox txtLI_CID;
        private System.Windows.Forms.ComboBox comboBoxLI_Status;
        private System.Windows.Forms.Button btnLI_Save;
        private System.Windows.Forms.Button btnLI_Delete;
        private System.Windows.Forms.Button btnLI_Clear;
        private System.Windows.Forms.Button btnLI_ShowDetails;
        private System.Windows.Forms.DataGridView dgvLoan;
        private System.Windows.Forms.Label lblLIPaid;
        private System.Windows.Forms.TextBox txtLIPaid;
        private System.Windows.Forms.DataGridViewTextBoxColumn LoanID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerID;
        private System.Windows.Forms.DataGridViewTextBoxColumn LoanType;
        private System.Windows.Forms.DataGridViewTextBoxColumn LStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn InterestRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn AmountPayable;
        private System.Windows.Forms.DataGridViewTextBoxColumn AmountLeft;
        private System.Windows.Forms.DataGridViewTextBoxColumn IncomeTex;
        private System.Windows.Forms.DataGridViewTextBoxColumn StartDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn EndDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn EmployeeID;
        private System.Windows.Forms.Label lblLITex;
        private System.Windows.Forms.ComboBox comboBoxLITex;
        private System.Windows.Forms.DateTimePicker dtpLI_End;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblLIOverDue;
        private System.Windows.Forms.Label lblLIActive;
        private System.Windows.Forms.Label lblLIDueSoon;
        private System.Windows.Forms.Button btnLIOverDue;
        private System.Windows.Forms.Button btnLIDueSoon;
        private System.Windows.Forms.Button btnLILoans;
        private System.Windows.Forms.FlowLayoutPanel fLPanelFilter;
    }
}