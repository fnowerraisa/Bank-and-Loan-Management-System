namespace WindowsFormsApp1
{
    partial class Loan_Officer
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
            this.lblLOWelcome = new System.Windows.Forms.Label();
            this.btnLOLogout = new System.Windows.Forms.Button();
            this.btnLOLoan = new System.Windows.Forms.Button();
            this.btnLOC = new System.Windows.Forms.Button();
            this.btnLO_Accounts = new System.Windows.Forms.Button();
            this.panelLO_Customer = new System.Windows.Forms.Panel();
            this.panelLO_Account = new System.Windows.Forms.Panel();
            this.panelLO_Loan = new System.Windows.Forms.Panel();
            this.fLPanelFilter2 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLOOverDue = new System.Windows.Forms.Button();
            this.btnLODueSoon = new System.Windows.Forms.Button();
            this.btnLOLoans = new System.Windows.Forms.Button();
            this.lblLODueSoon = new System.Windows.Forms.Label();
            this.lblLOActive = new System.Windows.Forms.Label();
            this.lblLOOverDue = new System.Windows.Forms.Label();
            this.txtML_Paid = new System.Windows.Forms.TextBox();
            this.dgvML_Loan = new System.Windows.Forms.DataGridView();
            this.LoanID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MLCustomerID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LoanType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InterestRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AmountPayable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AmountLeft = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IncomeTex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StartDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EndDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnML_ShowDetails = new System.Windows.Forms.Button();
            this.btnML_Clear = new System.Windows.Forms.Button();
            this.btnML_Save = new System.Windows.Forms.Button();
            this.comboBoxML_Status = new System.Windows.Forms.ComboBox();
            this.txtML_CID = new System.Windows.Forms.TextBox();
            this.txtML_Amount = new System.Windows.Forms.TextBox();
            this.txtML_Search = new System.Windows.Forms.TextBox();
            this.lblLI_CID = new System.Windows.Forms.Label();
            this.lblLI_Type = new System.Windows.Forms.Label();
            this.lblLI_Status = new System.Windows.Forms.Label();
            this.lblML_Search = new System.Windows.Forms.Label();
            this.comboBoxML_Type = new System.Windows.Forms.ComboBox();
            this.txtML_LID = new System.Windows.Forms.TextBox();
            this.lblLI_LID = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblML_End = new System.Windows.Forms.Label();
            this.lblML_Paid = new System.Windows.Forms.Label();
            this.lblML_Status = new System.Windows.Forms.Label();
            this.lblML_CID = new System.Windows.Forms.Label();
            this.dtpML_End = new System.Windows.Forms.DateTimePicker();
            this.lblML_Type = new System.Windows.Forms.Label();
            this.lblML_LID = new System.Windows.Forms.Label();
            this.lblML_Amount = new System.Windows.Forms.Label();
            this.richTextBox2 = new System.Windows.Forms.RichTextBox();
            this.btnLOViewA_Details = new System.Windows.Forms.Button();
            this.lblLOViewA_Search = new System.Windows.Forms.Label();
            this.txttLOViewA_Search = new System.Windows.Forms.TextBox();
            this.dgvLOViewA = new System.Windows.Forms.DataGridView();
            this.AccountID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ACustomerID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AccountType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Balance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtLOViewC_Occupation = new System.Windows.Forms.TextBox();
            this.txtLOViewC_Income = new System.Windows.Forms.TextBox();
            this.txtLOViewC_Contact = new System.Windows.Forms.TextBox();
            this.txtLOViewC_NID = new System.Windows.Forms.TextBox();
            this.lblLOViewC_DOB = new System.Windows.Forms.Label();
            this.lblLOViewC_Contacr = new System.Windows.Forms.Label();
            this.lblLOViewC_Name = new System.Windows.Forms.Label();
            this.lblLOViewC_Occupation = new System.Windows.Forms.Label();
            this.lblLOViewC_NID = new System.Windows.Forms.Label();
            this.lblLOViewC_Income = new System.Windows.Forms.Label();
            this.txtLOViewC_CID = new System.Windows.Forms.TextBox();
            this.lblLOViewC_CID = new System.Windows.Forms.Label();
            this.btnLO_ViewC_Save = new System.Windows.Forms.Button();
            this.btnLOViewCDetails = new System.Windows.Forms.Button();
            this.txtLOViewC_Search = new System.Windows.Forms.TextBox();
            this.lblLOViewC_Search = new System.Windows.Forms.Label();
            this.dgvLOViewC = new System.Windows.Forms.DataGridView();
            this.CustomerID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Occupation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Income = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CDOB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.txtLOViewC_Name = new System.Windows.Forms.TextBox();
            this.dtpLOViewC_DOB = new System.Windows.Forms.DateTimePicker();
            this.panelLO_Customer.SuspendLayout();
            this.panelLO_Account.SuspendLayout();
            this.panelLO_Loan.SuspendLayout();
            this.fLPanelFilter2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvML_Loan)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLOViewA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLOViewC)).BeginInit();
            this.SuspendLayout();
            // 
            // lblLOWelcome
            // 
            this.lblLOWelcome.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLOWelcome.AutoSize = true;
            this.lblLOWelcome.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblLOWelcome.Font = new System.Drawing.Font("Bell MT", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLOWelcome.Location = new System.Drawing.Point(612, 9);
            this.lblLOWelcome.Name = "lblLOWelcome";
            this.lblLOWelcome.Size = new System.Drawing.Size(25, 24);
            this.lblLOWelcome.TabIndex = 7;
            this.lblLOWelcome.Text = "   ";
            // 
            // btnLOLogout
            // 
            this.btnLOLogout.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLOLogout.Location = new System.Drawing.Point(2, 524);
            this.btnLOLogout.Name = "btnLOLogout";
            this.btnLOLogout.Size = new System.Drawing.Size(228, 56);
            this.btnLOLogout.TabIndex = 6;
            this.btnLOLogout.Text = "LOGOUT";
            this.btnLOLogout.UseVisualStyleBackColor = true;
            this.btnLOLogout.Click += new System.EventHandler(this.btnLOLogout_Click);
            // 
            // btnLOLoan
            // 
            this.btnLOLoan.BackColor = System.Drawing.Color.SlateGray;
            this.btnLOLoan.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLOLoan.Location = new System.Drawing.Point(2, 340);
            this.btnLOLoan.Name = "btnLOLoan";
            this.btnLOLoan.Size = new System.Drawing.Size(228, 178);
            this.btnLOLoan.TabIndex = 5;
            this.btnLOLoan.Text = "Manage Loans";
            this.btnLOLoan.UseVisualStyleBackColor = false;
            this.btnLOLoan.Click += new System.EventHandler(this.btnLOLoan_Click);
            // 
            // btnLOC
            // 
            this.btnLOC.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnLOC.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLOC.Location = new System.Drawing.Point(2, 0);
            this.btnLOC.Name = "btnLOC";
            this.btnLOC.Size = new System.Drawing.Size(228, 178);
            this.btnLOC.TabIndex = 4;
            this.btnLOC.Text = "View Customers";
            this.btnLOC.UseVisualStyleBackColor = false;
            this.btnLOC.Click += new System.EventHandler(this.btnLOC_Click);
            // 
            // btnLO_Accounts
            // 
            this.btnLO_Accounts.BackColor = System.Drawing.Color.DarkCyan;
            this.btnLO_Accounts.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLO_Accounts.Location = new System.Drawing.Point(2, 169);
            this.btnLO_Accounts.Name = "btnLO_Accounts";
            this.btnLO_Accounts.Size = new System.Drawing.Size(228, 178);
            this.btnLO_Accounts.TabIndex = 8;
            this.btnLO_Accounts.Text = "View Accounts";
            this.btnLO_Accounts.UseVisualStyleBackColor = false;
            this.btnLO_Accounts.Click += new System.EventHandler(this.btnLO_Accounts_Click);
            // 
            // panelLO_Customer
            // 
            this.panelLO_Customer.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panelLO_Customer.Controls.Add(this.panelLO_Account);
            this.panelLO_Customer.Controls.Add(this.txtLOViewC_Occupation);
            this.panelLO_Customer.Controls.Add(this.txtLOViewC_Income);
            this.panelLO_Customer.Controls.Add(this.txtLOViewC_Contact);
            this.panelLO_Customer.Controls.Add(this.txtLOViewC_NID);
            this.panelLO_Customer.Controls.Add(this.lblLOViewC_DOB);
            this.panelLO_Customer.Controls.Add(this.lblLOViewC_Contacr);
            this.panelLO_Customer.Controls.Add(this.lblLOViewC_Name);
            this.panelLO_Customer.Controls.Add(this.lblLOViewC_Occupation);
            this.panelLO_Customer.Controls.Add(this.lblLOViewC_NID);
            this.panelLO_Customer.Controls.Add(this.lblLOViewC_Income);
            this.panelLO_Customer.Controls.Add(this.txtLOViewC_CID);
            this.panelLO_Customer.Controls.Add(this.lblLOViewC_CID);
            this.panelLO_Customer.Controls.Add(this.btnLO_ViewC_Save);
            this.panelLO_Customer.Controls.Add(this.btnLOViewCDetails);
            this.panelLO_Customer.Controls.Add(this.txtLOViewC_Search);
            this.panelLO_Customer.Controls.Add(this.lblLOViewC_Search);
            this.panelLO_Customer.Controls.Add(this.dgvLOViewC);
            this.panelLO_Customer.Controls.Add(this.richTextBox1);
            this.panelLO_Customer.Controls.Add(this.txtLOViewC_Name);
            this.panelLO_Customer.Controls.Add(this.dtpLOViewC_DOB);
            this.panelLO_Customer.Location = new System.Drawing.Point(236, 36);
            this.panelLO_Customer.Name = "panelLO_Customer";
            this.panelLO_Customer.Size = new System.Drawing.Size(1016, 552);
            this.panelLO_Customer.TabIndex = 9;
            // 
            // panelLO_Account
            // 
            this.panelLO_Account.BackColor = System.Drawing.Color.DarkCyan;
            this.panelLO_Account.Controls.Add(this.panelLO_Loan);
            this.panelLO_Account.Controls.Add(this.richTextBox2);
            this.panelLO_Account.Controls.Add(this.btnLOViewA_Details);
            this.panelLO_Account.Controls.Add(this.lblLOViewA_Search);
            this.panelLO_Account.Controls.Add(this.txttLOViewA_Search);
            this.panelLO_Account.Controls.Add(this.dgvLOViewA);
            this.panelLO_Account.Location = new System.Drawing.Point(0, 3);
            this.panelLO_Account.Name = "panelLO_Account";
            this.panelLO_Account.Size = new System.Drawing.Size(1016, 573);
            this.panelLO_Account.TabIndex = 0;
            // 
            // panelLO_Loan
            // 
            this.panelLO_Loan.BackColor = System.Drawing.Color.SlateGray;
            this.panelLO_Loan.Controls.Add(this.fLPanelFilter2);
            this.panelLO_Loan.Controls.Add(this.lblLODueSoon);
            this.panelLO_Loan.Controls.Add(this.lblLOActive);
            this.panelLO_Loan.Controls.Add(this.lblLOOverDue);
            this.panelLO_Loan.Controls.Add(this.txtML_Paid);
            this.panelLO_Loan.Controls.Add(this.dgvML_Loan);
            this.panelLO_Loan.Controls.Add(this.btnML_ShowDetails);
            this.panelLO_Loan.Controls.Add(this.btnML_Clear);
            this.panelLO_Loan.Controls.Add(this.btnML_Save);
            this.panelLO_Loan.Controls.Add(this.comboBoxML_Status);
            this.panelLO_Loan.Controls.Add(this.txtML_CID);
            this.panelLO_Loan.Controls.Add(this.txtML_Amount);
            this.panelLO_Loan.Controls.Add(this.txtML_Search);
            this.panelLO_Loan.Controls.Add(this.lblLI_CID);
            this.panelLO_Loan.Controls.Add(this.lblLI_Type);
            this.panelLO_Loan.Controls.Add(this.lblLI_Status);
            this.panelLO_Loan.Controls.Add(this.lblML_Search);
            this.panelLO_Loan.Controls.Add(this.comboBoxML_Type);
            this.panelLO_Loan.Controls.Add(this.txtML_LID);
            this.panelLO_Loan.Controls.Add(this.lblLI_LID);
            this.panelLO_Loan.Controls.Add(this.panel1);
            this.panelLO_Loan.Location = new System.Drawing.Point(0, 0);
            this.panelLO_Loan.Name = "panelLO_Loan";
            this.panelLO_Loan.Size = new System.Drawing.Size(1013, 549);
            this.panelLO_Loan.TabIndex = 0;
            this.panelLO_Loan.Paint += new System.Windows.Forms.PaintEventHandler(this.panelLO_Loan_Paint);
            // 
            // fLPanelFilter2
            // 
            this.fLPanelFilter2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.fLPanelFilter2.Controls.Add(this.btnLOOverDue);
            this.fLPanelFilter2.Controls.Add(this.btnLODueSoon);
            this.fLPanelFilter2.Controls.Add(this.btnLOLoans);
            this.fLPanelFilter2.Location = new System.Drawing.Point(318, 260);
            this.fLPanelFilter2.Name = "fLPanelFilter2";
            this.fLPanelFilter2.Size = new System.Drawing.Size(355, 40);
            this.fLPanelFilter2.TabIndex = 64;
            // 
            // btnLOOverDue
            // 
            this.btnLOOverDue.BackColor = System.Drawing.Color.IndianRed;
            this.btnLOOverDue.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLOOverDue.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnLOOverDue.Location = new System.Drawing.Point(3, 3);
            this.btnLOOverDue.Name = "btnLOOverDue";
            this.btnLOOverDue.Size = new System.Drawing.Size(109, 40);
            this.btnLOOverDue.TabIndex = 34;
            this.btnLOOverDue.Text = "OverDue";
            this.btnLOOverDue.UseVisualStyleBackColor = false;
            this.btnLOOverDue.Click += new System.EventHandler(this.btnLOOverDue_Click);
            // 
            // btnLODueSoon
            // 
            this.btnLODueSoon.BackColor = System.Drawing.Color.Gold;
            this.btnLODueSoon.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLODueSoon.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnLODueSoon.Location = new System.Drawing.Point(118, 3);
            this.btnLODueSoon.Name = "btnLODueSoon";
            this.btnLODueSoon.Size = new System.Drawing.Size(109, 40);
            this.btnLODueSoon.TabIndex = 35;
            this.btnLODueSoon.Text = "Due Soon";
            this.btnLODueSoon.UseVisualStyleBackColor = false;
            this.btnLODueSoon.Click += new System.EventHandler(this.btnLODueSoon_Click);
            // 
            // btnLOLoans
            // 
            this.btnLOLoans.BackColor = System.Drawing.Color.DarkGray;
            this.btnLOLoans.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLOLoans.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnLOLoans.Location = new System.Drawing.Point(233, 3);
            this.btnLOLoans.Name = "btnLOLoans";
            this.btnLOLoans.Size = new System.Drawing.Size(109, 40);
            this.btnLOLoans.TabIndex = 36;
            this.btnLOLoans.Text = "All Loans";
            this.btnLOLoans.UseVisualStyleBackColor = false;
            this.btnLOLoans.Click += new System.EventHandler(this.btnLOLoans_Click);
            // 
            // lblLODueSoon
            // 
            this.lblLODueSoon.AutoSize = true;
            this.lblLODueSoon.BackColor = System.Drawing.Color.Gold;
            this.lblLODueSoon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLODueSoon.Location = new System.Drawing.Point(421, 219);
            this.lblLODueSoon.Name = "lblLODueSoon";
            this.lblLODueSoon.Size = new System.Drawing.Size(18, 25);
            this.lblLODueSoon.TabIndex = 63;
            this.lblLODueSoon.Text = " ";
            // 
            // lblLOActive
            // 
            this.lblLOActive.AutoSize = true;
            this.lblLOActive.BackColor = System.Drawing.Color.DarkGray;
            this.lblLOActive.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLOActive.Location = new System.Drawing.Point(732, 218);
            this.lblLOActive.Name = "lblLOActive";
            this.lblLOActive.Size = new System.Drawing.Size(18, 25);
            this.lblLOActive.TabIndex = 62;
            this.lblLOActive.Text = " ";
            // 
            // lblLOOverDue
            // 
            this.lblLOOverDue.AutoSize = true;
            this.lblLOOverDue.BackColor = System.Drawing.Color.IndianRed;
            this.lblLOOverDue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLOOverDue.Location = new System.Drawing.Point(138, 219);
            this.lblLOOverDue.Name = "lblLOOverDue";
            this.lblLOOverDue.Size = new System.Drawing.Size(18, 25);
            this.lblLOOverDue.TabIndex = 61;
            this.lblLOOverDue.Text = " ";
            // 
            // txtML_Paid
            // 
            this.txtML_Paid.Location = new System.Drawing.Point(552, 58);
            this.txtML_Paid.Name = "txtML_Paid";
            this.txtML_Paid.Size = new System.Drawing.Size(310, 26);
            this.txtML_Paid.TabIndex = 51;
            this.txtML_Paid.Visible = false;
            // 
            // dgvML_Loan
            // 
            this.dgvML_Loan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvML_Loan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.LoanID,
            this.MLCustomerID,
            this.LoanType,
            this.LStatus,
            this.Amount,
            this.InterestRate,
            this.AmountPayable,
            this.AmountLeft,
            this.IncomeTex,
            this.StartDate,
            this.EndDate});
            this.dgvML_Loan.Location = new System.Drawing.Point(3, 306);
            this.dgvML_Loan.MultiSelect = false;
            this.dgvML_Loan.Name = "dgvML_Loan";
            this.dgvML_Loan.RowHeadersWidth = 62;
            this.dgvML_Loan.RowTemplate.Height = 28;
            this.dgvML_Loan.Size = new System.Drawing.Size(1010, 240);
            this.dgvML_Loan.TabIndex = 49;
            this.dgvML_Loan.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvML_Loan_CellFormatting);
            this.dgvML_Loan.DoubleClick += new System.EventHandler(this.dgvML_Loan_DoubleClick);
            // 
            // LoanID
            // 
            this.LoanID.DataPropertyName = "LoanID";
            this.LoanID.HeaderText = "Loan ID";
            this.LoanID.MinimumWidth = 8;
            this.LoanID.Name = "LoanID";
            this.LoanID.Width = 150;
            // 
            // MLCustomerID
            // 
            this.MLCustomerID.DataPropertyName = "CustomerID";
            this.MLCustomerID.HeaderText = "Customer ID";
            this.MLCustomerID.MinimumWidth = 8;
            this.MLCustomerID.Name = "MLCustomerID";
            this.MLCustomerID.Width = 150;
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
            // btnML_ShowDetails
            // 
            this.btnML_ShowDetails.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnML_ShowDetails.Location = new System.Drawing.Point(908, 24);
            this.btnML_ShowDetails.Name = "btnML_ShowDetails";
            this.btnML_ShowDetails.Size = new System.Drawing.Size(97, 39);
            this.btnML_ShowDetails.TabIndex = 48;
            this.btnML_ShowDetails.Text = "Show Details";
            this.btnML_ShowDetails.UseVisualStyleBackColor = true;
            this.btnML_ShowDetails.Visible = false;
            this.btnML_ShowDetails.Click += new System.EventHandler(this.btnML_ShowDetails_Click);
            // 
            // btnML_Clear
            // 
            this.btnML_Clear.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnML_Clear.Location = new System.Drawing.Point(908, 144);
            this.btnML_Clear.Name = "btnML_Clear";
            this.btnML_Clear.Size = new System.Drawing.Size(97, 43);
            this.btnML_Clear.TabIndex = 47;
            this.btnML_Clear.Text = "Clear";
            this.btnML_Clear.UseVisualStyleBackColor = true;
            this.btnML_Clear.Click += new System.EventHandler(this.btnML_Clear_Click);
            // 
            // btnML_Save
            // 
            this.btnML_Save.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnML_Save.Location = new System.Drawing.Point(908, 72);
            this.btnML_Save.Name = "btnML_Save";
            this.btnML_Save.Size = new System.Drawing.Size(97, 45);
            this.btnML_Save.TabIndex = 45;
            this.btnML_Save.Text = "Save";
            this.btnML_Save.UseVisualStyleBackColor = true;
            this.btnML_Save.Click += new System.EventHandler(this.btnML_Save_Click);
            // 
            // comboBoxML_Status
            // 
            this.comboBoxML_Status.FormattingEnabled = true;
            this.comboBoxML_Status.Items.AddRange(new object[] {
            "Accepted",
            "Pending",
            "Rejected"});
            this.comboBoxML_Status.Location = new System.Drawing.Point(552, 108);
            this.comboBoxML_Status.Name = "comboBoxML_Status";
            this.comboBoxML_Status.Size = new System.Drawing.Size(310, 28);
            this.comboBoxML_Status.TabIndex = 44;
            // 
            // txtML_CID
            // 
            this.txtML_CID.Location = new System.Drawing.Point(153, 110);
            this.txtML_CID.Name = "txtML_CID";
            this.txtML_CID.Size = new System.Drawing.Size(248, 26);
            this.txtML_CID.TabIndex = 43;
            // 
            // txtML_Amount
            // 
            this.txtML_Amount.Location = new System.Drawing.Point(552, 59);
            this.txtML_Amount.Name = "txtML_Amount";
            this.txtML_Amount.Size = new System.Drawing.Size(308, 26);
            this.txtML_Amount.TabIndex = 42;
            this.txtML_Amount.Visible = false;
            // 
            // txtML_Search
            // 
            this.txtML_Search.Location = new System.Drawing.Point(318, 12);
            this.txtML_Search.Name = "txtML_Search";
            this.txtML_Search.Size = new System.Drawing.Size(325, 26);
            this.txtML_Search.TabIndex = 40;
            this.txtML_Search.TextChanged += new System.EventHandler(this.txtML_Search_TextChanged);
            // 
            // lblLI_CID
            // 
            this.lblLI_CID.AutoSize = true;
            this.lblLI_CID.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLI_CID.Location = new System.Drawing.Point(-190, 42);
            this.lblLI_CID.Name = "lblLI_CID";
            this.lblLI_CID.Size = new System.Drawing.Size(118, 23);
            this.lblLI_CID.TabIndex = 39;
            this.lblLI_CID.Text = "Customer ID";
            // 
            // lblLI_Type
            // 
            this.lblLI_Type.AutoSize = true;
            this.lblLI_Type.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLI_Type.Location = new System.Drawing.Point(-190, 80);
            this.lblLI_Type.Name = "lblLI_Type";
            this.lblLI_Type.Size = new System.Drawing.Size(52, 23);
            this.lblLI_Type.TabIndex = 38;
            this.lblLI_Type.Text = "Type";
            // 
            // lblLI_Status
            // 
            this.lblLI_Status.AutoSize = true;
            this.lblLI_Status.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLI_Status.Location = new System.Drawing.Point(-190, 133);
            this.lblLI_Status.Name = "lblLI_Status";
            this.lblLI_Status.Size = new System.Drawing.Size(63, 23);
            this.lblLI_Status.TabIndex = 37;
            this.lblLI_Status.Text = "Status";
            // 
            // lblML_Search
            // 
            this.lblML_Search.AutoSize = true;
            this.lblML_Search.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblML_Search.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblML_Search.ForeColor = System.Drawing.SystemColors.Control;
            this.lblML_Search.Location = new System.Drawing.Point(242, 13);
            this.lblML_Search.Name = "lblML_Search";
            this.lblML_Search.Size = new System.Drawing.Size(70, 25);
            this.lblML_Search.TabIndex = 33;
            this.lblML_Search.Text = "Search";
            // 
            // comboBoxML_Type
            // 
            this.comboBoxML_Type.FormattingEnabled = true;
            this.comboBoxML_Type.Items.AddRange(new object[] {
            "Mortage",
            "Vehicle",
            "Personal",
            "Student",
            "Business"});
            this.comboBoxML_Type.Location = new System.Drawing.Point(153, 159);
            this.comboBoxML_Type.Name = "comboBoxML_Type";
            this.comboBoxML_Type.Size = new System.Drawing.Size(248, 28);
            this.comboBoxML_Type.TabIndex = 32;
            // 
            // txtML_LID
            // 
            this.txtML_LID.Location = new System.Drawing.Point(153, 59);
            this.txtML_LID.Name = "txtML_LID";
            this.txtML_LID.Size = new System.Drawing.Size(248, 26);
            this.txtML_LID.TabIndex = 31;
            // 
            // lblLI_LID
            // 
            this.lblLI_LID.AutoSize = true;
            this.lblLI_LID.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLI_LID.Location = new System.Drawing.Point(-190, 0);
            this.lblLI_LID.Name = "lblLI_LID";
            this.lblLI_LID.Size = new System.Drawing.Size(79, 23);
            this.lblLI_LID.TabIndex = 30;
            this.lblLI_LID.Text = "Loan ID";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Lavender;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblML_End);
            this.panel1.Controls.Add(this.lblML_Paid);
            this.panel1.Controls.Add(this.lblML_Status);
            this.panel1.Controls.Add(this.lblML_CID);
            this.panel1.Controls.Add(this.dtpML_End);
            this.panel1.Controls.Add(this.lblML_Type);
            this.panel1.Controls.Add(this.lblML_LID);
            this.panel1.Controls.Add(this.lblML_Amount);
            this.panel1.Location = new System.Drawing.Point(0, 45);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(880, 158);
            this.panel1.TabIndex = 65;
            // 
            // lblML_End
            // 
            this.lblML_End.AutoSize = true;
            this.lblML_End.BackColor = System.Drawing.Color.Transparent;
            this.lblML_End.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblML_End.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblML_End.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblML_End.Location = new System.Drawing.Point(421, 113);
            this.lblML_End.Name = "lblML_End";
            this.lblML_End.Size = new System.Drawing.Size(91, 25);
            this.lblML_End.TabIndex = 60;
            this.lblML_End.Text = "End Date";
            // 
            // lblML_Paid
            // 
            this.lblML_Paid.AutoSize = true;
            this.lblML_Paid.BackColor = System.Drawing.Color.Transparent;
            this.lblML_Paid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblML_Paid.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblML_Paid.Location = new System.Drawing.Point(421, 11);
            this.lblML_Paid.Name = "lblML_Paid";
            this.lblML_Paid.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblML_Paid.Size = new System.Drawing.Size(120, 25);
            this.lblML_Paid.TabIndex = 50;
            this.lblML_Paid.Text = "Amount Paid";
            this.lblML_Paid.Visible = false;
            // 
            // lblML_Status
            // 
            this.lblML_Status.AutoSize = true;
            this.lblML_Status.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblML_Status.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblML_Status.Location = new System.Drawing.Point(421, 60);
            this.lblML_Status.Name = "lblML_Status";
            this.lblML_Status.Size = new System.Drawing.Size(65, 25);
            this.lblML_Status.TabIndex = 56;
            this.lblML_Status.Text = "Status";
            // 
            // lblML_CID
            // 
            this.lblML_CID.AutoSize = true;
            this.lblML_CID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblML_CID.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblML_CID.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblML_CID.Location = new System.Drawing.Point(15, 64);
            this.lblML_CID.Name = "lblML_CID";
            this.lblML_CID.Size = new System.Drawing.Size(120, 25);
            this.lblML_CID.TabIndex = 58;
            this.lblML_CID.Text = "Customer ID";
            // 
            // dtpML_End
            // 
            this.dtpML_End.Location = new System.Drawing.Point(550, 110);
            this.dtpML_End.Name = "dtpML_End";
            this.dtpML_End.Size = new System.Drawing.Size(308, 26);
            this.dtpML_End.TabIndex = 59;
            // 
            // lblML_Type
            // 
            this.lblML_Type.AutoSize = true;
            this.lblML_Type.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblML_Type.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblML_Type.Location = new System.Drawing.Point(15, 113);
            this.lblML_Type.Name = "lblML_Type";
            this.lblML_Type.Size = new System.Drawing.Size(54, 25);
            this.lblML_Type.TabIndex = 57;
            this.lblML_Type.Text = "Type";
            // 
            // lblML_LID
            // 
            this.lblML_LID.AutoSize = true;
            this.lblML_LID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblML_LID.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblML_LID.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblML_LID.Location = new System.Drawing.Point(15, 11);
            this.lblML_LID.Name = "lblML_LID";
            this.lblML_LID.Size = new System.Drawing.Size(81, 25);
            this.lblML_LID.TabIndex = 55;
            this.lblML_LID.Text = "Loan ID";
            // 
            // lblML_Amount
            // 
            this.lblML_Amount.AutoSize = true;
            this.lblML_Amount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblML_Amount.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblML_Amount.Location = new System.Drawing.Point(421, 11);
            this.lblML_Amount.Name = "lblML_Amount";
            this.lblML_Amount.Size = new System.Drawing.Size(78, 25);
            this.lblML_Amount.TabIndex = 36;
            this.lblML_Amount.Text = "Amount";
            this.lblML_Amount.Visible = false;
            // 
            // richTextBox2
            // 
            this.richTextBox2.Font = new System.Drawing.Font("Bell MT", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBox2.Location = new System.Drawing.Point(442, 16);
            this.richTextBox2.Name = "richTextBox2";
            this.richTextBox2.ReadOnly = true;
            this.richTextBox2.Size = new System.Drawing.Size(170, 49);
            this.richTextBox2.TabIndex = 4;
            this.richTextBox2.Text = "   Account List";
            // 
            // btnLOViewA_Details
            // 
            this.btnLOViewA_Details.Font = new System.Drawing.Font("Cooper Black", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLOViewA_Details.Location = new System.Drawing.Point(836, 78);
            this.btnLOViewA_Details.Name = "btnLOViewA_Details";
            this.btnLOViewA_Details.Size = new System.Drawing.Size(155, 54);
            this.btnLOViewA_Details.TabIndex = 3;
            this.btnLOViewA_Details.Text = "Show Details";
            this.btnLOViewA_Details.UseVisualStyleBackColor = true;
            this.btnLOViewA_Details.Visible = false;
            this.btnLOViewA_Details.Click += new System.EventHandler(this.btnLOViewA_Details_Click);
            // 
            // lblLOViewA_Search
            // 
            this.lblLOViewA_Search.AutoSize = true;
            this.lblLOViewA_Search.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLOViewA_Search.Location = new System.Drawing.Point(170, 97);
            this.lblLOViewA_Search.Name = "lblLOViewA_Search";
            this.lblLOViewA_Search.Size = new System.Drawing.Size(81, 23);
            this.lblLOViewA_Search.TabIndex = 2;
            this.lblLOViewA_Search.Text = "Search";
            // 
            // txttLOViewA_Search
            // 
            this.txttLOViewA_Search.Location = new System.Drawing.Point(274, 94);
            this.txttLOViewA_Search.Name = "txttLOViewA_Search";
            this.txttLOViewA_Search.Size = new System.Drawing.Size(513, 26);
            this.txttLOViewA_Search.TabIndex = 1;
            this.txttLOViewA_Search.TextChanged += new System.EventHandler(this.txttLOViewA_Search_TextChanged);
            // 
            // dgvLOViewA
            // 
            this.dgvLOViewA.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLOViewA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLOViewA.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.AccountID,
            this.ACustomerID,
            this.AccountType,
            this.Balance,
            this.AStatus});
            this.dgvLOViewA.Location = new System.Drawing.Point(0, 150);
            this.dgvLOViewA.Name = "dgvLOViewA";
            this.dgvLOViewA.RowHeadersWidth = 62;
            this.dgvLOViewA.RowTemplate.Height = 28;
            this.dgvLOViewA.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLOViewA.Size = new System.Drawing.Size(1016, 399);
            this.dgvLOViewA.TabIndex = 0;
            // 
            // AccountID
            // 
            this.AccountID.DataPropertyName = "AccountID";
            this.AccountID.HeaderText = "Account ID";
            this.AccountID.MinimumWidth = 8;
            this.AccountID.Name = "AccountID";
            this.AccountID.ReadOnly = true;
            // 
            // ACustomerID
            // 
            this.ACustomerID.DataPropertyName = "CustomerID";
            this.ACustomerID.HeaderText = "Customer ID";
            this.ACustomerID.MinimumWidth = 8;
            this.ACustomerID.Name = "ACustomerID";
            this.ACustomerID.ReadOnly = true;
            // 
            // AccountType
            // 
            this.AccountType.DataPropertyName = "AccountType";
            this.AccountType.HeaderText = "Account Type";
            this.AccountType.MinimumWidth = 8;
            this.AccountType.Name = "AccountType";
            this.AccountType.ReadOnly = true;
            // 
            // Balance
            // 
            this.Balance.DataPropertyName = "Balance";
            this.Balance.HeaderText = "Balance";
            this.Balance.MinimumWidth = 8;
            this.Balance.Name = "Balance";
            this.Balance.ReadOnly = true;
            // 
            // AStatus
            // 
            this.AStatus.DataPropertyName = "AStatus";
            this.AStatus.HeaderText = "Status";
            this.AStatus.MinimumWidth = 8;
            this.AStatus.Name = "AStatus";
            this.AStatus.ReadOnly = true;
            // 
            // txtLOViewC_Occupation
            // 
            this.txtLOViewC_Occupation.Location = new System.Drawing.Point(231, 202);
            this.txtLOViewC_Occupation.Name = "txtLOViewC_Occupation";
            this.txtLOViewC_Occupation.Size = new System.Drawing.Size(221, 26);
            this.txtLOViewC_Occupation.TabIndex = 39;
            // 
            // txtLOViewC_Income
            // 
            this.txtLOViewC_Income.Location = new System.Drawing.Point(234, 252);
            this.txtLOViewC_Income.Name = "txtLOViewC_Income";
            this.txtLOViewC_Income.Size = new System.Drawing.Size(221, 26);
            this.txtLOViewC_Income.TabIndex = 38;
            // 
            // txtLOViewC_Contact
            // 
            this.txtLOViewC_Contact.Location = new System.Drawing.Point(639, 150);
            this.txtLOViewC_Contact.Name = "txtLOViewC_Contact";
            this.txtLOViewC_Contact.Size = new System.Drawing.Size(221, 26);
            this.txtLOViewC_Contact.TabIndex = 36;
            // 
            // txtLOViewC_NID
            // 
            this.txtLOViewC_NID.Location = new System.Drawing.Point(639, 204);
            this.txtLOViewC_NID.Name = "txtLOViewC_NID";
            this.txtLOViewC_NID.Size = new System.Drawing.Size(221, 26);
            this.txtLOViewC_NID.TabIndex = 35;
            // 
            // lblLOViewC_DOB
            // 
            this.lblLOViewC_DOB.AutoSize = true;
            this.lblLOViewC_DOB.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLOViewC_DOB.Location = new System.Drawing.Point(505, 97);
            this.lblLOViewC_DOB.Name = "lblLOViewC_DOB";
            this.lblLOViewC_DOB.Size = new System.Drawing.Size(121, 23);
            this.lblLOViewC_DOB.TabIndex = 33;
            this.lblLOViewC_DOB.Text = "Date of Birth";
            // 
            // lblLOViewC_Contacr
            // 
            this.lblLOViewC_Contacr.AutoSize = true;
            this.lblLOViewC_Contacr.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLOViewC_Contacr.Location = new System.Drawing.Point(505, 153);
            this.lblLOViewC_Contacr.Name = "lblLOViewC_Contacr";
            this.lblLOViewC_Contacr.Size = new System.Drawing.Size(77, 23);
            this.lblLOViewC_Contacr.TabIndex = 32;
            this.lblLOViewC_Contacr.Text = "Contact";
            // 
            // lblLOViewC_Name
            // 
            this.lblLOViewC_Name.AutoSize = true;
            this.lblLOViewC_Name.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLOViewC_Name.Location = new System.Drawing.Point(97, 151);
            this.lblLOViewC_Name.Name = "lblLOViewC_Name";
            this.lblLOViewC_Name.Size = new System.Drawing.Size(59, 23);
            this.lblLOViewC_Name.TabIndex = 31;
            this.lblLOViewC_Name.Text = "Name";
            // 
            // lblLOViewC_Occupation
            // 
            this.lblLOViewC_Occupation.AutoSize = true;
            this.lblLOViewC_Occupation.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLOViewC_Occupation.Location = new System.Drawing.Point(97, 205);
            this.lblLOViewC_Occupation.Name = "lblLOViewC_Occupation";
            this.lblLOViewC_Occupation.Size = new System.Drawing.Size(106, 23);
            this.lblLOViewC_Occupation.TabIndex = 30;
            this.lblLOViewC_Occupation.Text = "Occupation";
            // 
            // lblLOViewC_NID
            // 
            this.lblLOViewC_NID.AutoSize = true;
            this.lblLOViewC_NID.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLOViewC_NID.Location = new System.Drawing.Point(505, 203);
            this.lblLOViewC_NID.Name = "lblLOViewC_NID";
            this.lblLOViewC_NID.Size = new System.Drawing.Size(107, 23);
            this.lblLOViewC_NID.TabIndex = 29;
            this.lblLOViewC_NID.Text = "National ID";
            // 
            // lblLOViewC_Income
            // 
            this.lblLOViewC_Income.AutoSize = true;
            this.lblLOViewC_Income.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLOViewC_Income.Location = new System.Drawing.Point(97, 252);
            this.lblLOViewC_Income.Name = "lblLOViewC_Income";
            this.lblLOViewC_Income.Size = new System.Drawing.Size(71, 23);
            this.lblLOViewC_Income.TabIndex = 28;
            this.lblLOViewC_Income.Text = "Income";
            // 
            // txtLOViewC_CID
            // 
            this.txtLOViewC_CID.Location = new System.Drawing.Point(234, 97);
            this.txtLOViewC_CID.Name = "txtLOViewC_CID";
            this.txtLOViewC_CID.Size = new System.Drawing.Size(221, 26);
            this.txtLOViewC_CID.TabIndex = 26;
            // 
            // lblLOViewC_CID
            // 
            this.lblLOViewC_CID.AutoSize = true;
            this.lblLOViewC_CID.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLOViewC_CID.Location = new System.Drawing.Point(97, 100);
            this.lblLOViewC_CID.Name = "lblLOViewC_CID";
            this.lblLOViewC_CID.Size = new System.Drawing.Size(118, 23);
            this.lblLOViewC_CID.TabIndex = 25;
            this.lblLOViewC_CID.Text = "Customer ID";
            // 
            // btnLO_ViewC_Save
            // 
            this.btnLO_ViewC_Save.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLO_ViewC_Save.Location = new System.Drawing.Point(886, 153);
            this.btnLO_ViewC_Save.Name = "btnLO_ViewC_Save";
            this.btnLO_ViewC_Save.Size = new System.Drawing.Size(105, 60);
            this.btnLO_ViewC_Save.TabIndex = 20;
            this.btnLO_ViewC_Save.Text = "Save";
            this.btnLO_ViewC_Save.UseVisualStyleBackColor = true;
            this.btnLO_ViewC_Save.Click += new System.EventHandler(this.btnLO_ViewC_Save_Click);
            // 
            // btnLOViewCDetails
            // 
            this.btnLOViewCDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLOViewCDetails.Location = new System.Drawing.Point(878, 237);
            this.btnLOViewCDetails.Name = "btnLOViewCDetails";
            this.btnLOViewCDetails.Size = new System.Drawing.Size(127, 38);
            this.btnLOViewCDetails.TabIndex = 19;
            this.btnLOViewCDetails.Text = "Show Details";
            this.btnLOViewCDetails.UseVisualStyleBackColor = true;
            this.btnLOViewCDetails.Visible = false;
            this.btnLOViewCDetails.Click += new System.EventHandler(this.btnLOViewCDetails_Click);
            // 
            // txtLOViewC_Search
            // 
            this.txtLOViewC_Search.Location = new System.Drawing.Point(639, 249);
            this.txtLOViewC_Search.Name = "txtLOViewC_Search";
            this.txtLOViewC_Search.Size = new System.Drawing.Size(223, 26);
            this.txtLOViewC_Search.TabIndex = 18;
            this.txtLOViewC_Search.TextChanged += new System.EventHandler(this.txtLOVCSearch_TextChanged);
            // 
            // lblLOViewC_Search
            // 
            this.lblLOViewC_Search.AutoSize = true;
            this.lblLOViewC_Search.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLOViewC_Search.Location = new System.Drawing.Point(505, 255);
            this.lblLOViewC_Search.Name = "lblLOViewC_Search";
            this.lblLOViewC_Search.Size = new System.Drawing.Size(61, 20);
            this.lblLOViewC_Search.TabIndex = 17;
            this.lblLOViewC_Search.Text = "Search";
            // 
            // dgvLOViewC
            // 
            this.dgvLOViewC.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLOViewC.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CustomerID,
            this.CName,
            this.Occupation,
            this.Income,
            this.CDOB,
            this.CPhone});
            this.dgvLOViewC.Location = new System.Drawing.Point(32, 312);
            this.dgvLOViewC.Name = "dgvLOViewC";
            this.dgvLOViewC.RowHeadersWidth = 62;
            this.dgvLOViewC.RowTemplate.Height = 28;
            this.dgvLOViewC.Size = new System.Drawing.Size(959, 232);
            this.dgvLOViewC.TabIndex = 15;
            // 
            // CustomerID
            // 
            this.CustomerID.DataPropertyName = "CustomerID";
            this.CustomerID.HeaderText = "Customer ID";
            this.CustomerID.MinimumWidth = 8;
            this.CustomerID.Name = "CustomerID";
            this.CustomerID.ReadOnly = true;
            this.CustomerID.Width = 150;
            // 
            // CName
            // 
            this.CName.DataPropertyName = "CName";
            this.CName.HeaderText = "Name";
            this.CName.MinimumWidth = 8;
            this.CName.Name = "CName";
            this.CName.ReadOnly = true;
            this.CName.Width = 150;
            // 
            // Occupation
            // 
            this.Occupation.DataPropertyName = "Occupation";
            this.Occupation.HeaderText = "Occupation";
            this.Occupation.MinimumWidth = 8;
            this.Occupation.Name = "Occupation";
            this.Occupation.ReadOnly = true;
            this.Occupation.Width = 150;
            // 
            // Income
            // 
            this.Income.DataPropertyName = "Income";
            this.Income.HeaderText = "Income";
            this.Income.MinimumWidth = 8;
            this.Income.Name = "Income";
            this.Income.ReadOnly = true;
            this.Income.Width = 150;
            // 
            // CDOB
            // 
            this.CDOB.DataPropertyName = "CDOB";
            this.CDOB.HeaderText = "Birth Date";
            this.CDOB.MinimumWidth = 8;
            this.CDOB.Name = "CDOB";
            this.CDOB.ReadOnly = true;
            this.CDOB.Width = 150;
            // 
            // CPhone
            // 
            this.CPhone.DataPropertyName = "CPhone";
            this.CPhone.HeaderText = "CPhone";
            this.CPhone.MinimumWidth = 8;
            this.CPhone.Name = "CPhone";
            this.CPhone.ReadOnly = true;
            this.CPhone.Width = 150;
            // 
            // richTextBox1
            // 
            this.richTextBox1.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBox1.Location = new System.Drawing.Point(393, 16);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.ReadOnly = true;
            this.richTextBox1.Size = new System.Drawing.Size(246, 37);
            this.richTextBox1.TabIndex = 14;
            this.richTextBox1.Text = "            Customer List";
            // 
            // txtLOViewC_Name
            // 
            this.txtLOViewC_Name.Location = new System.Drawing.Point(234, 150);
            this.txtLOViewC_Name.Name = "txtLOViewC_Name";
            this.txtLOViewC_Name.Size = new System.Drawing.Size(221, 26);
            this.txtLOViewC_Name.TabIndex = 40;
            // 
            // dtpLOViewC_DOB
            // 
            this.dtpLOViewC_DOB.Location = new System.Drawing.Point(639, 94);
            this.dtpLOViewC_DOB.Name = "dtpLOViewC_DOB";
            this.dtpLOViewC_DOB.Size = new System.Drawing.Size(221, 26);
            this.dtpLOViewC_DOB.TabIndex = 41;
            // 
            // Loan_Officer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1253, 592);
            this.Controls.Add(this.panelLO_Customer);
            this.Controls.Add(this.btnLO_Accounts);
            this.Controls.Add(this.lblLOWelcome);
            this.Controls.Add(this.btnLOLogout);
            this.Controls.Add(this.btnLOLoan);
            this.Controls.Add(this.btnLOC);
            this.Name = "Loan_Officer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Loan_Officer";
            this.Load += new System.EventHandler(this.Loan_Officer_Load);
            this.panelLO_Customer.ResumeLayout(false);
            this.panelLO_Customer.PerformLayout();
            this.panelLO_Account.ResumeLayout(false);
            this.panelLO_Account.PerformLayout();
            this.panelLO_Loan.ResumeLayout(false);
            this.panelLO_Loan.PerformLayout();
            this.fLPanelFilter2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvML_Loan)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLOViewA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLOViewC)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLOWelcome;
        private System.Windows.Forms.Button btnLOLogout;
        private System.Windows.Forms.Button btnLOLoan;
        private System.Windows.Forms.Button btnLOC;
        private System.Windows.Forms.Button btnLO_Accounts;
        private System.Windows.Forms.Panel panelLO_Customer;
        private System.Windows.Forms.Panel panelLO_Account;
        private System.Windows.Forms.Panel panelLO_Loan;
        private System.Windows.Forms.Button btnLOViewCDetails;
        private System.Windows.Forms.TextBox txtLOViewC_Search;
        private System.Windows.Forms.Label lblLOViewC_Search;
        private System.Windows.Forms.DataGridView dgvLOViewC;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Occupation;
        private System.Windows.Forms.DataGridViewTextBoxColumn Income;
        private System.Windows.Forms.DataGridViewTextBoxColumn CDOB;
        private System.Windows.Forms.DataGridViewTextBoxColumn CPhone;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Button btnLO_ViewC_Save;
        private System.Windows.Forms.TextBox txtLOViewC_Name;
        private System.Windows.Forms.TextBox txtLOViewC_Occupation;
        private System.Windows.Forms.TextBox txtLOViewC_Income;
        private System.Windows.Forms.TextBox txtLOViewC_Contact;
        private System.Windows.Forms.TextBox txtLOViewC_NID;
        private System.Windows.Forms.Label lblLOViewC_DOB;
        private System.Windows.Forms.Label lblLOViewC_Contacr;
        private System.Windows.Forms.Label lblLOViewC_Name;
        private System.Windows.Forms.Label lblLOViewC_Occupation;
        private System.Windows.Forms.Label lblLOViewC_NID;
        private System.Windows.Forms.Label lblLOViewC_Income;
        private System.Windows.Forms.TextBox txtLOViewC_CID;
        private System.Windows.Forms.Label lblLOViewC_CID;
        private System.Windows.Forms.RichTextBox richTextBox2;
        private System.Windows.Forms.Button btnLOViewA_Details;
        private System.Windows.Forms.Label lblLOViewA_Search;
        private System.Windows.Forms.TextBox txttLOViewA_Search;
        private System.Windows.Forms.DataGridView dgvLOViewA;
        private System.Windows.Forms.DataGridViewTextBoxColumn AccountID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ACustomerID;
        private System.Windows.Forms.DataGridViewTextBoxColumn AccountType;
        private System.Windows.Forms.DataGridViewTextBoxColumn Balance;
        private System.Windows.Forms.DataGridViewTextBoxColumn AStatus;
        private System.Windows.Forms.TextBox txtML_Paid;
        private System.Windows.Forms.Label lblML_Paid;
        private System.Windows.Forms.DataGridView dgvML_Loan;
        private System.Windows.Forms.Button btnML_ShowDetails;
        private System.Windows.Forms.Button btnML_Clear;
        private System.Windows.Forms.Button btnML_Save;
        private System.Windows.Forms.ComboBox comboBoxML_Status;
        private System.Windows.Forms.TextBox txtML_CID;
        private System.Windows.Forms.TextBox txtML_Amount;
        private System.Windows.Forms.TextBox txtML_Search;
        private System.Windows.Forms.Label lblLI_CID;
        private System.Windows.Forms.Label lblLI_Type;
        private System.Windows.Forms.Label lblLI_Status;
        private System.Windows.Forms.Label lblML_Amount;
        private System.Windows.Forms.Label lblML_Search;
        private System.Windows.Forms.ComboBox comboBoxML_Type;
        private System.Windows.Forms.TextBox txtML_LID;
        private System.Windows.Forms.Label lblLI_LID;
        private System.Windows.Forms.Label lblML_CID;
        private System.Windows.Forms.Label lblML_Type;
        private System.Windows.Forms.Label lblML_Status;
        private System.Windows.Forms.Label lblML_LID;
        private System.Windows.Forms.DataGridViewTextBoxColumn LoanID;
        private System.Windows.Forms.DataGridViewTextBoxColumn MLCustomerID;
        private System.Windows.Forms.DataGridViewTextBoxColumn LoanType;
        private System.Windows.Forms.DataGridViewTextBoxColumn LStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn InterestRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn AmountPayable;
        private System.Windows.Forms.DataGridViewTextBoxColumn AmountLeft;
        private System.Windows.Forms.DataGridViewTextBoxColumn IncomeTex;
        private System.Windows.Forms.DataGridViewTextBoxColumn StartDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn EndDate;
        private System.Windows.Forms.Label lblML_End;
        private System.Windows.Forms.DateTimePicker dtpML_End;
        private System.Windows.Forms.DateTimePicker dtpLOViewC_DOB;
        private System.Windows.Forms.Label lblLODueSoon;
        private System.Windows.Forms.Label lblLOActive;
        private System.Windows.Forms.Label lblLOOverDue;
        private System.Windows.Forms.FlowLayoutPanel fLPanelFilter2;
        private System.Windows.Forms.Button btnLOOverDue;
        private System.Windows.Forms.Button btnLODueSoon;
        private System.Windows.Forms.Button btnLOLoans;
        private System.Windows.Forms.Panel panel1;
    }
}