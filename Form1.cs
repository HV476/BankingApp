namespace BankingApp
{
    public partial class Form1 : Form
    {
        private string accountHolder;
        private long accountNumber;
        private decimal balance = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private bool GetAccountDetails()
        {
            accountHolder = txtAccountHolder.Text.Trim();

            if (string.IsNullOrWhiteSpace(accountHolder))
            {
                MessageBox.Show("Please enter Account Holder Name.");
                txtAccountHolder.Focus();
                return false;
            }

            if (!long.TryParse(txtAccountNumber.Text, out accountNumber))
            {
                MessageBox.Show("Please enter a valid Account Number.");
                txtAccountNumber.Focus();
                return false;
            }

            return true;
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            if (!GetAccountDetails())
            {
                return;
            }

            if (!decimal.TryParse(txtDeposit.Text, out decimal deposit) || deposit <= 0)
            {
                MessageBox.Show("Please enter a valid deposit amount.");
                txtDeposit.Focus();
                return;
            }

            balance += deposit;

            lblBalance.Text = "Rs. " + balance.ToString("N2");

            txtDeposit.Clear();

            MessageBox.Show("Money Deposited Successfully!");
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            if (!GetAccountDetails())
            {
                return;
            }

            if (!decimal.TryParse(txtWithdraw.Text, out decimal withdraw) || withdraw <= 0)
            {
                MessageBox.Show("Please enter a valid withdrawal amount.");
                txtWithdraw.Focus();
                return;
            }

            if (withdraw > balance)
            {
                MessageBox.Show("Insufficient Balance!");
                txtWithdraw.Focus();
                return;
            }

            balance -= withdraw;

            lblBalance.Text = "Rs. " + balance.ToString("N2");

            txtWithdraw.Clear();

            MessageBox.Show("Money Withdrawn Successfully!");
        }

        private void btnAccountDetails_Click(object sender, EventArgs e)
        {
            if (!GetAccountDetails())
            {
                return;
            }

            string details =
                "Account Holder: " + accountHolder + "\n" +
                "Account Number: " + accountNumber + "\n" +
                "Available Balance: Rs. " + balance.ToString("N2");

            MessageBox.Show(details, "Account Details");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void txtWithdraw_TextChanged(object sender, EventArgs e)
        {
        }
    }
}