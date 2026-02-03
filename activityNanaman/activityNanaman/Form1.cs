namespace activityNanaman
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            int total = 0;
            if (rdoHawaiian.Checked)
            {
                if (rdoSmall.Checked)
                {
                    total += 500;
                }
                else if (rdoMedium.Checked)
                {
                    total += 650;
                }
                else if (rdoLarge.Checked)
                {
                    total += 750;
                }
            }
            else if (rdoItalian.Checked)
            {
                if (rdoSmall.Checked)
                {
                    total += 450;
                }
                else if (rdoMedium.Checked)
                {
                    total += 550;
                }
                else if (rdoLarge.Checked)
                {
                    total += 650;
                }
            }
            else if (rdoOverload.Checked)
            {
                if (rdoSmall.Checked)
                {
                    total += 750;
                }
                else if (rdoMedium.Checked)
                {
                    total += 850;
                }
                else if (rdoLarge.Checked)
                {
                    total += 950;
                }
            }

            if (cbCheese.Checked)
            {
                total += 50;
            }
            if (cbBacon.Checked)
            {
                total += 75;
            }
            if (cbBellPepper.Checked)
            {
                total += 50;
            }
            if (cbPepperoni.Checked)
            {
                total += 50;
            }

            txtTotalAmount.Text = total.ToString();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            panel1.Enabled = true;
            panel2.Enabled = true;
            panel3.Enabled = true;
            groupBox1.Enabled = true;
            btnStart.Visible = false;
            btnEnd.Visible = true;
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            panel1.Enabled = false;
            panel2.Enabled = false;
            panel3.Enabled = false;
            groupBox1.Enabled = false;
            btnStart.Visible = true;
            btnEnd.Visible = false;

            txtTotalAmount.Clear();
            txtAmountPaid.Clear();
            txtChange.Clear();

            rdoHawaiian.Checked = false;
            rdoItalian.Checked = false;
            rdoOverload.Checked = false;
            cbBacon.Checked = false;
            cbPepperoni.Checked = false;
            cbCheese.Checked = false;
            cbBellPepper.Checked = false;
            rdoSmall.Checked = false;
            rdoMedium.Checked = false;
            rdoLarge.Checked = false;
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            int amountPaid = int.Parse(txtAmountPaid.Text);
            int totalAmount = int.Parse(txtTotalAmount.Text);

            int change = amountPaid - totalAmount;
            if (amountPaid < totalAmount)
            {
                txtChange.Text = "Insufficient Amount Paid";
            }
            else
            {
                txtChange.Text = change.ToString();
            }
        }
    }
}
