namespace exercise9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Xirdala_Click(object sender, EventArgs e)
        {
            if (txtAmount.Text == "")
            {
                MessageBox.Show("Zəhmət olmasa məbləği daxil edin!");
                return;
            }

            int amount = int.Parse(txtAmount.Text);

            if (amount < 1)
            {
                MessageBox.Show("Məbləğ 1 və ya ondan böyük olmalıdır!");
                return;
            }

            int n500 = 0, n200 = 0, n100 = 0, n50 = 0, n20 = 0, n10 = 0, n5 = 0, n1 = 0;

            if (amount >= 500)
            {
                n500 = amount / 500;
                amount %= 500;
            }
            if (amount >= 200)
            {
                n200 = amount / 200;
                amount %= 200;
            }
            if (amount >= 100)
            {
                n100 = amount / 100;
                amount %= 100;
            }
            if (amount >= 50)
            {
                n50 = amount / 50;
                amount %= 50;
            }
            if (amount >= 20)
            {
                n20 = amount / 20;
                amount %= 20;
            }
            if (amount >= 10)
            {
                n10 = amount / 10;
                amount %= 10;
            }
            if (amount >= 5)
            {
                n5 = amount / 5;
                amount %= 5;
            }
            if (amount >= 1)
            {
                n1 = amount;
            }

            lb500.Text = n500 + " ədəd";
            lb200.Text = n200 + " ədəd";
            lb100.Text = n100 + " ədəd";
            lb50.Text = n50 + " ədəd";
            lb20.Text = n20 + " ədəd";
            lb10.Text = n10 + " ədəd";
            lb5.Text = n5 + " ədəd";
            lb1.Text = n1 + " ədəd";


        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtAmount.Text = "";
            lb500.Text = "500 manat";
            lb200.Text = "200 manat";
            lb100.Text = "100 manat";
            lb50.Text = "50 manat";
            lb20.Text = "20 manat";
            lb10.Text = "10 manat";
            lb5.Text = "5 manat";
            lb1.Text = "1 manat";

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void lb5_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
