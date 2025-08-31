using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace ConsoleApp1
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\lenovo\Documents\ATMDB.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;Encrypt=False;");
        public static string accountNum;
        private void label7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void SignUpBtn_Click(object sender, EventArgs e)
        {
            Account acc = new Account();
            acc.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void login_Load(object sender, EventArgs e)
        {

        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select count(*) from AccoutTable where AccoutNumber= '" + Accnum.Text + "' and Pin = '" +
                Pin.Text + " ' ", conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows[0][0].ToString() == "1")
            {
                accountNum = Accnum.Text;
                hom home = new hom();
                home.Show();
                this.Hide();
                conn.Close();
            }
            else
            {
                MessageBox.Show("Wrong Account Number or Pin");
            }
            conn.Close();
        }

        private void Accnum_TextChanged(object sender, EventArgs e)
        {
            //form validation for int
            string input = Accnum.Text.Trim(); // Assuming textBox3 is the account number textbox

            if (string.IsNullOrWhiteSpace(input))
            {
                errorac.Text = "Account Number is required";
            }
            else if (!long.TryParse(input, out _)) // Use long for 11 digits
            {
                errorac.Text = "Account Number must be numeric";
            }
            else if (input.Length != 11)
            {
                errorac.Text = "Account Number must be exactly 11 digits";
            }
            else
            {
                errorac.Text = "";
            }

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void Pin_TextChanged(object sender, EventArgs e)
        {
            //form validation for int
            string input = Pin.Text.Trim(); // Assuming textBox3 is the account number textbox

            if (string.IsNullOrWhiteSpace(input))
            {
                errorp.Text = "pin is required";
            }
            else if (!long.TryParse(input, out _)) // Use long for 11 digits
            {
                errorp.Text = "pin must be numeric";
            }
            else if (input.Length != 4)
            {
                errorp.Text = "Pin must be exactly 4 digits";
            }
            else
            {
                errorp.Text = "";
            }
        }

        private void label10_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
