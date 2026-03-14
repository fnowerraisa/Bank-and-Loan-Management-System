namespace WindowsFormsApp1
{
    partial class CustomerOverView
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
            this.btncovback = new System.Windows.Forms.Button();
            this.btncovlogout = new System.Windows.Forms.Button();
            this.lblCOV_CID = new System.Windows.Forms.Label();
            this.txtCOV_CID = new System.Windows.Forms.TextBox();
            this.lblCOV_Search = new System.Windows.Forms.Label();
            this.lblCOV_Income = new System.Windows.Forms.Label();
            this.lblCOV_NID = new System.Windows.Forms.Label();
            this.lblCOV_Occupation = new System.Windows.Forms.Label();
            this.lblCOV_Name = new System.Windows.Forms.Label();
            this.lblCOV_Phone = new System.Windows.Forms.Label();
            this.lblCOV_DOB = new System.Windows.Forms.Label();
            this.txtCOV_Search = new System.Windows.Forms.TextBox();
            this.txtCOV_NID = new System.Windows.Forms.TextBox();
            this.txtCOV_Phone = new System.Windows.Forms.TextBox();
            this.txtCOV_Income = new System.Windows.Forms.TextBox();
            this.txtCOV_Occupation = new System.Windows.Forms.TextBox();
            this.txtCOV_Name = new System.Windows.Forms.TextBox();
            this.btnC_Save = new System.Windows.Forms.Button();
            this.btnC_Clear = new System.Windows.Forms.Button();
            this.btnC_Delete = new System.Windows.Forms.Button();
            this.btnC_ShowDetails = new System.Windows.Forms.Button();
            this.dgvCOV = new System.Windows.Forms.DataGridView();
            this.CustomerID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Occupation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Income = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CDOB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NationalID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dtpCOV_DOB = new System.Windows.Forms.DateTimePicker();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCOV)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btncovback
            // 
            this.btncovback.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncovback.Location = new System.Drawing.Point(12, 550);
            this.btncovback.Name = "btncovback";
            this.btncovback.Size = new System.Drawing.Size(105, 47);
            this.btncovback.TabIndex = 0;
            this.btncovback.Text = "Back";
            this.btncovback.UseVisualStyleBackColor = true;
            this.btncovback.Click += new System.EventHandler(this.btncovback_Click);
            // 
            // btncovlogout
            // 
            this.btncovlogout.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncovlogout.Location = new System.Drawing.Point(945, 553);
            this.btncovlogout.Name = "btncovlogout";
            this.btncovlogout.Size = new System.Drawing.Size(105, 44);
            this.btncovlogout.TabIndex = 1;
            this.btncovlogout.Text = "LOGOUT";
            this.btncovlogout.UseVisualStyleBackColor = true;
            this.btncovlogout.Click += new System.EventHandler(this.btncovlogout_Click);
            // 
            // lblCOV_CID
            // 
            this.lblCOV_CID.AutoSize = true;
            this.lblCOV_CID.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCOV_CID.Location = new System.Drawing.Point(22, 62);
            this.lblCOV_CID.Name = "lblCOV_CID";
            this.lblCOV_CID.Size = new System.Drawing.Size(118, 23);
            this.lblCOV_CID.TabIndex = 2;
            this.lblCOV_CID.Text = "Customer ID";
            // 
            // txtCOV_CID
            // 
            this.txtCOV_CID.Location = new System.Drawing.Point(164, 59);
            this.txtCOV_CID.Name = "txtCOV_CID";
            this.txtCOV_CID.Size = new System.Drawing.Size(180, 26);
            this.txtCOV_CID.TabIndex = 10;
            // 
            // lblCOV_Search
            // 
            this.lblCOV_Search.AutoSize = true;
            this.lblCOV_Search.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCOV_Search.Location = new System.Drawing.Point(222, 292);
            this.lblCOV_Search.Name = "lblCOV_Search";
            this.lblCOV_Search.Size = new System.Drawing.Size(68, 23);
            this.lblCOV_Search.TabIndex = 11;
            this.lblCOV_Search.Text = "Search";
            // 
            // lblCOV_Income
            // 
            this.lblCOV_Income.AutoSize = true;
            this.lblCOV_Income.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCOV_Income.Location = new System.Drawing.Point(22, 208);
            this.lblCOV_Income.Name = "lblCOV_Income";
            this.lblCOV_Income.Size = new System.Drawing.Size(71, 23);
            this.lblCOV_Income.TabIndex = 12;
            this.lblCOV_Income.Text = "Income";
            // 
            // lblCOV_NID
            // 
            this.lblCOV_NID.AutoSize = true;
            this.lblCOV_NID.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCOV_NID.Location = new System.Drawing.Point(412, 161);
            this.lblCOV_NID.Name = "lblCOV_NID";
            this.lblCOV_NID.Size = new System.Drawing.Size(107, 23);
            this.lblCOV_NID.TabIndex = 13;
            this.lblCOV_NID.Text = "National ID";
            // 
            // lblCOV_Occupation
            // 
            this.lblCOV_Occupation.AutoSize = true;
            this.lblCOV_Occupation.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCOV_Occupation.Location = new System.Drawing.Point(22, 157);
            this.lblCOV_Occupation.Name = "lblCOV_Occupation";
            this.lblCOV_Occupation.Size = new System.Drawing.Size(106, 23);
            this.lblCOV_Occupation.TabIndex = 14;
            this.lblCOV_Occupation.Text = "Occupation";
            // 
            // lblCOV_Name
            // 
            this.lblCOV_Name.AutoSize = true;
            this.lblCOV_Name.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCOV_Name.Location = new System.Drawing.Point(22, 108);
            this.lblCOV_Name.Name = "lblCOV_Name";
            this.lblCOV_Name.Size = new System.Drawing.Size(59, 23);
            this.lblCOV_Name.TabIndex = 15;
            this.lblCOV_Name.Text = "Name";
            // 
            // lblCOV_Phone
            // 
            this.lblCOV_Phone.AutoSize = true;
            this.lblCOV_Phone.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCOV_Phone.Location = new System.Drawing.Point(412, 111);
            this.lblCOV_Phone.Name = "lblCOV_Phone";
            this.lblCOV_Phone.Size = new System.Drawing.Size(77, 23);
            this.lblCOV_Phone.TabIndex = 16;
            this.lblCOV_Phone.Text = "Contact";
            // 
            // lblCOV_DOB
            // 
            this.lblCOV_DOB.AutoSize = true;
            this.lblCOV_DOB.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCOV_DOB.Location = new System.Drawing.Point(412, 62);
            this.lblCOV_DOB.Name = "lblCOV_DOB";
            this.lblCOV_DOB.Size = new System.Drawing.Size(121, 23);
            this.lblCOV_DOB.TabIndex = 17;
            this.lblCOV_DOB.Text = "Date of Birth";
            // 
            // txtCOV_Search
            // 
            this.txtCOV_Search.Location = new System.Drawing.Point(314, 289);
            this.txtCOV_Search.Name = "txtCOV_Search";
            this.txtCOV_Search.Size = new System.Drawing.Size(456, 26);
            this.txtCOV_Search.TabIndex = 18;
            this.txtCOV_Search.TextChanged += new System.EventHandler(this.txtCOV_Search_TextChanged);
            // 
            // txtCOV_NID
            // 
            this.txtCOV_NID.Location = new System.Drawing.Point(558, 158);
            this.txtCOV_NID.Name = "txtCOV_NID";
            this.txtCOV_NID.Size = new System.Drawing.Size(170, 26);
            this.txtCOV_NID.TabIndex = 19;
            // 
            // txtCOV_Phone
            // 
            this.txtCOV_Phone.Location = new System.Drawing.Point(558, 108);
            this.txtCOV_Phone.Name = "txtCOV_Phone";
            this.txtCOV_Phone.Size = new System.Drawing.Size(170, 26);
            this.txtCOV_Phone.TabIndex = 20;
            // 
            // txtCOV_Income
            // 
            this.txtCOV_Income.Location = new System.Drawing.Point(164, 205);
            this.txtCOV_Income.Name = "txtCOV_Income";
            this.txtCOV_Income.Size = new System.Drawing.Size(180, 26);
            this.txtCOV_Income.TabIndex = 22;
            // 
            // txtCOV_Occupation
            // 
            this.txtCOV_Occupation.Location = new System.Drawing.Point(164, 158);
            this.txtCOV_Occupation.Name = "txtCOV_Occupation";
            this.txtCOV_Occupation.Size = new System.Drawing.Size(180, 26);
            this.txtCOV_Occupation.TabIndex = 23;
            // 
            // txtCOV_Name
            // 
            this.txtCOV_Name.Location = new System.Drawing.Point(164, 108);
            this.txtCOV_Name.Name = "txtCOV_Name";
            this.txtCOV_Name.Size = new System.Drawing.Size(180, 26);
            this.txtCOV_Name.TabIndex = 24;
            // 
            // btnC_Save
            // 
            this.btnC_Save.BackColor = System.Drawing.Color.SeaGreen;
            this.btnC_Save.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnC_Save.ForeColor = System.Drawing.Color.White;
            this.btnC_Save.Location = new System.Drawing.Point(904, 54);
            this.btnC_Save.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnC_Save.Name = "btnC_Save";
            this.btnC_Save.Size = new System.Drawing.Size(126, 56);
            this.btnC_Save.TabIndex = 25;
            this.btnC_Save.Text = "Save";
            this.btnC_Save.UseVisualStyleBackColor = false;
            this.btnC_Save.Click += new System.EventHandler(this.btnC_Save_Click);
            // 
            // btnC_Clear
            // 
            this.btnC_Clear.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnC_Clear.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnC_Clear.ForeColor = System.Drawing.Color.White;
            this.btnC_Clear.Location = new System.Drawing.Point(904, 209);
            this.btnC_Clear.Name = "btnC_Clear";
            this.btnC_Clear.Size = new System.Drawing.Size(126, 47);
            this.btnC_Clear.TabIndex = 26;
            this.btnC_Clear.Text = "Clear";
            this.btnC_Clear.UseVisualStyleBackColor = false;
            this.btnC_Clear.Click += new System.EventHandler(this.btnC_Clear_Click);
            // 
            // btnC_Delete
            // 
            this.btnC_Delete.BackColor = System.Drawing.Color.Red;
            this.btnC_Delete.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnC_Delete.ForeColor = System.Drawing.Color.White;
            this.btnC_Delete.Location = new System.Drawing.Point(904, 130);
            this.btnC_Delete.Name = "btnC_Delete";
            this.btnC_Delete.Size = new System.Drawing.Size(126, 54);
            this.btnC_Delete.TabIndex = 27;
            this.btnC_Delete.Text = "Delete";
            this.btnC_Delete.UseVisualStyleBackColor = false;
            this.btnC_Delete.Click += new System.EventHandler(this.btnC_Delete_Click);
            // 
            // btnC_ShowDetails
            // 
            this.btnC_ShowDetails.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnC_ShowDetails.Location = new System.Drawing.Point(904, 270);
            this.btnC_ShowDetails.Name = "btnC_ShowDetails";
            this.btnC_ShowDetails.Size = new System.Drawing.Size(126, 45);
            this.btnC_ShowDetails.TabIndex = 28;
            this.btnC_ShowDetails.Text = "Show Details";
            this.btnC_ShowDetails.UseVisualStyleBackColor = true;
            this.btnC_ShowDetails.Visible = false;
            this.btnC_ShowDetails.Click += new System.EventHandler(this.btnC_ShowDetails_Click);
            // 
            // dgvCOV
            // 
            this.dgvCOV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCOV.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CustomerID,
            this.CName,
            this.Occupation,
            this.Income,
            this.CDOB,
            this.CPhone,
            this.NationalID});
            this.dgvCOV.Location = new System.Drawing.Point(12, 328);
            this.dgvCOV.MultiSelect = false;
            this.dgvCOV.Name = "dgvCOV";
            this.dgvCOV.RowHeadersWidth = 62;
            this.dgvCOV.RowTemplate.Height = 28;
            this.dgvCOV.Size = new System.Drawing.Size(1038, 216);
            this.dgvCOV.TabIndex = 29;
            this.dgvCOV.DoubleClick += new System.EventHandler(this.dgvCOV_DoubleClick);
            // 
            // CustomerID
            // 
            this.CustomerID.DataPropertyName = "CustomerID";
            this.CustomerID.HeaderText = "Customer ID";
            this.CustomerID.MinimumWidth = 8;
            this.CustomerID.Name = "CustomerID";
            this.CustomerID.Width = 150;
            // 
            // CName
            // 
            this.CName.DataPropertyName = "CName";
            this.CName.HeaderText = "Name";
            this.CName.MinimumWidth = 8;
            this.CName.Name = "CName";
            this.CName.Width = 150;
            // 
            // Occupation
            // 
            this.Occupation.DataPropertyName = "Occupation";
            this.Occupation.HeaderText = "Occupation";
            this.Occupation.MinimumWidth = 8;
            this.Occupation.Name = "Occupation";
            this.Occupation.Width = 150;
            // 
            // Income
            // 
            this.Income.DataPropertyName = "Income";
            this.Income.HeaderText = "Income";
            this.Income.MinimumWidth = 8;
            this.Income.Name = "Income";
            this.Income.Width = 150;
            // 
            // CDOB
            // 
            this.CDOB.DataPropertyName = "CDOB";
            this.CDOB.HeaderText = "Date Of Birth";
            this.CDOB.MinimumWidth = 8;
            this.CDOB.Name = "CDOB";
            this.CDOB.Width = 150;
            // 
            // CPhone
            // 
            this.CPhone.DataPropertyName = "CPhone";
            this.CPhone.HeaderText = "Contacts";
            this.CPhone.MinimumWidth = 8;
            this.CPhone.Name = "CPhone";
            this.CPhone.Width = 150;
            // 
            // NationalID
            // 
            this.NationalID.DataPropertyName = "NationalID";
            this.NationalID.HeaderText = "National ID";
            this.NationalID.MinimumWidth = 8;
            this.NationalID.Name = "NationalID";
            this.NationalID.Width = 150;
            // 
            // dtpCOV_DOB
            // 
            this.dtpCOV_DOB.Location = new System.Drawing.Point(558, 59);
            this.dtpCOV_DOB.Name = "dtpCOV_DOB";
            this.dtpCOV_DOB.Size = new System.Drawing.Size(170, 26);
            this.dtpCOV_DOB.TabIndex = 30;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.dtpCOV_DOB);
            this.panel1.Controls.Add(this.txtCOV_Phone);
            this.panel1.Controls.Add(this.txtCOV_NID);
            this.panel1.Controls.Add(this.lblCOV_Income);
            this.panel1.Controls.Add(this.lblCOV_Occupation);
            this.panel1.Controls.Add(this.lblCOV_Name);
            this.panel1.Controls.Add(this.txtCOV_Income);
            this.panel1.Controls.Add(this.txtCOV_Occupation);
            this.panel1.Controls.Add(this.txtCOV_Name);
            this.panel1.Controls.Add(this.lblCOV_CID);
            this.panel1.Controls.Add(this.lblCOV_NID);
            this.panel1.Controls.Add(this.lblCOV_Phone);
            this.panel1.Controls.Add(this.lblCOV_DOB);
            this.panel1.Controls.Add(this.txtCOV_CID);
            this.panel1.Location = new System.Drawing.Point(113, 25);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(761, 255);
            this.panel1.TabIndex = 31;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(22, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 22);
            this.label1.TabIndex = 31;
            this.label1.Text = "Customer Info:";
            // 
            // CustomerOverView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(1062, 604);
            this.Controls.Add(this.dgvCOV);
            this.Controls.Add(this.txtCOV_Search);
            this.Controls.Add(this.lblCOV_Search);
            this.Controls.Add(this.btnC_ShowDetails);
            this.Controls.Add(this.btnC_Delete);
            this.Controls.Add(this.btnC_Clear);
            this.Controls.Add(this.btnC_Save);
            this.Controls.Add(this.btncovlogout);
            this.Controls.Add(this.btncovback);
            this.Controls.Add(this.panel1);
            this.Name = "CustomerOverView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CustomerOverView";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCOV)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btncovback;
        private System.Windows.Forms.Button btncovlogout;
        private System.Windows.Forms.Label lblCOV_CID;
        private System.Windows.Forms.TextBox txtCOV_CID;
        private System.Windows.Forms.Label lblCOV_Search;
        private System.Windows.Forms.Label lblCOV_Income;
        private System.Windows.Forms.Label lblCOV_NID;
        private System.Windows.Forms.Label lblCOV_Occupation;
        private System.Windows.Forms.Label lblCOV_Name;
        private System.Windows.Forms.Label lblCOV_Phone;
        private System.Windows.Forms.Label lblCOV_DOB;
        private System.Windows.Forms.TextBox txtCOV_Search;
        private System.Windows.Forms.TextBox txtCOV_NID;
        private System.Windows.Forms.TextBox txtCOV_Phone;
        private System.Windows.Forms.TextBox txtCOV_Income;
        private System.Windows.Forms.TextBox txtCOV_Occupation;
        private System.Windows.Forms.TextBox txtCOV_Name;
        private System.Windows.Forms.Button btnC_Save;
        private System.Windows.Forms.Button btnC_Clear;
        private System.Windows.Forms.Button btnC_Delete;
        private System.Windows.Forms.Button btnC_ShowDetails;
        private System.Windows.Forms.DataGridView dgvCOV;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Occupation;
        private System.Windows.Forms.DataGridViewTextBoxColumn Income;
        private System.Windows.Forms.DataGridViewTextBoxColumn CDOB;
        private System.Windows.Forms.DataGridViewTextBoxColumn CPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn NationalID;
        private System.Windows.Forms.DateTimePicker dtpCOV_DOB;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
    }
}