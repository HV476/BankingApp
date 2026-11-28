namespace BankingApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblAccountHolder = new Label();
            txtAccountHolder = new TextBox();
            lblAccountNumber = new Label();
            txtAccountNumber = new TextBox();
            lblDeposit = new Label();
            txtDeposit = new TextBox();
            lblWithdraw = new Label();
            txtWithdraw = new TextBox();
            lblBalanceHeading = new Label();
            lblBalance = new Label();
            btnDeposit = new Button();
            btnWithdraw = new Button();
            btnAccountDetails = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(206, 46);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(423, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "BANKING APPLICATION";
            // 
            // lblAccountHolder
            // 
            lblAccountHolder.AutoSize = true;
            lblAccountHolder.Location = new Point(28, 122);
            lblAccountHolder.Name = "lblAccountHolder";
            lblAccountHolder.Size = new Size(192, 25);
            lblAccountHolder.TabIndex = 1;
            lblAccountHolder.Text = "Account Holder Name:";
            // 
            // txtAccountHolder
            // 
            txtAccountHolder.Location = new Point(239, 116);
            txtAccountHolder.Name = "txtAccountHolder";
            txtAccountHolder.Size = new Size(150, 31);
            txtAccountHolder.TabIndex = 2;
            // 
            // lblAccountNumber
            // 
            lblAccountNumber.AutoSize = true;
            lblAccountNumber.Location = new Point(28, 160);
            lblAccountNumber.Name = "lblAccountNumber";
            lblAccountNumber.Size = new Size(151, 25);
            lblAccountNumber.TabIndex = 3;
            lblAccountNumber.Text = "Account Number:";
            // 
            // txtAccountNumber
            // 
            txtAccountNumber.Location = new Point(239, 154);
            txtAccountNumber.Name = "txtAccountNumber";
            txtAccountNumber.Size = new Size(150, 31);
            txtAccountNumber.TabIndex = 4;
            // 
            // lblDeposit
            // 
            lblDeposit.AutoSize = true;
            lblDeposit.Location = new Point(28, 203);
            lblDeposit.Name = "lblDeposit";
            lblDeposit.Size = new Size(186, 25);
            lblDeposit.TabIndex = 5;
            lblDeposit.Text = "Deposit Amount (Rs.):";
            // 
            // txtDeposit
            // 
            txtDeposit.Location = new Point(239, 197);
            txtDeposit.Name = "txtDeposit";
            txtDeposit.Size = new Size(150, 31);
            txtDeposit.TabIndex = 6;
            // 
            // lblWithdraw
            // 
            lblWithdraw.AutoSize = true;
            lblWithdraw.Location = new Point(28, 246);
            lblWithdraw.Name = "lblWithdraw";
            lblWithdraw.Size = new Size(200, 25);
            lblWithdraw.TabIndex = 7;
            lblWithdraw.Text = "Withdraw Amount (Rs.):";
            // 
            // txtWithdraw
            // 
            txtWithdraw.Location = new Point(239, 240);
            txtWithdraw.Name = "txtWithdraw";
            txtWithdraw.Size = new Size(150, 31);
            txtWithdraw.TabIndex = 8;
            txtWithdraw.TextChanged += txtWithdraw_TextChanged;
            // 
            // lblBalanceHeading
            // 
            lblBalanceHeading.AutoSize = true;
            lblBalanceHeading.Location = new Point(28, 288);
            lblBalanceHeading.Name = "lblBalanceHeading";
            lblBalanceHeading.Size = new Size(151, 25);
            lblBalanceHeading.TabIndex = 9;
            lblBalanceHeading.Text = "Available Balance:";
            // 
            // lblBalance
            // 
            lblBalance.AutoSize = true;
            lblBalance.Location = new Point(132, 321);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(74, 25);
            lblBalance.TabIndex = 10;
            lblBalance.Text = "Rs. 0.00";
            // 
            // btnDeposit
            // 
            btnDeposit.BackColor = Color.Red;
            btnDeposit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeposit.Location = new Point(28, 361);
            btnDeposit.Name = "btnDeposit";
            btnDeposit.Size = new Size(112, 34);
            btnDeposit.TabIndex = 11;
            btnDeposit.Text = "Deposit";
            btnDeposit.UseVisualStyleBackColor = false;
            btnDeposit.Click += btnDeposit_Click;
            // 
            // btnWithdraw
            // 
            btnWithdraw.BackColor = Color.Lime;
            btnWithdraw.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnWithdraw.Location = new Point(164, 361);
            btnWithdraw.Name = "btnWithdraw";
            btnWithdraw.Size = new Size(112, 34);
            btnWithdraw.TabIndex = 12;
            btnWithdraw.Text = "Withdraw";
            btnWithdraw.UseVisualStyleBackColor = false;
            btnWithdraw.Click += btnWithdraw_Click;
            // 
            // btnAccountDetails
            // 
            btnAccountDetails.BackColor = Color.Cyan;
            btnAccountDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAccountDetails.Location = new Point(69, 411);
            btnAccountDetails.Name = "btnAccountDetails";
            btnAccountDetails.Size = new Size(159, 34);
            btnAccountDetails.TabIndex = 13;
            btnAccountDetails.Text = "Account Details";
            btnAccountDetails.UseVisualStyleBackColor = false;
            btnAccountDetails.Click += btnAccountDetails_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(878, 544);
            Controls.Add(btnAccountDetails);
            Controls.Add(btnWithdraw);
            Controls.Add(btnDeposit);
            Controls.Add(lblBalance);
            Controls.Add(lblBalanceHeading);
            Controls.Add(txtWithdraw);
            Controls.Add(lblWithdraw);
            Controls.Add(txtDeposit);
            Controls.Add(lblDeposit);
            Controls.Add(txtAccountNumber);
            Controls.Add(lblAccountNumber);
            Controls.Add(txtAccountHolder);
            Controls.Add(lblAccountHolder);
            Controls.Add(lblTitle);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Banking Application";
            Load += Form1_Load;
            Click += txtWithdraw_TextChanged;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblAccountHolder;
        private TextBox txtAccountHolder;
        private Label lblAccountNumber;
        private TextBox txtAccountNumber;
        private Label lblDeposit;
        private TextBox txtDeposit;
        private Label lblWithdraw;
        private TextBox txtWithdraw;
        private Label lblBalanceHeading;
        private Label lblBalance;
        private Button btnDeposit;
        private Button btnWithdraw;
        private Button btnAccountDetails;
    }
}
