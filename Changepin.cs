using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConsoleApp1
{
    public partial class Changepin : Form
    {
        public Changepin()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            hom Home = new hom();
            Home.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\lenovo\Documents\ATMDB.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;Encrypt=False;");
        string Acc = login.accountNum;

        private void button1_Click(object sender, EventArgs e)
        {
            if (Pin1.Text == "" || Pin2.Text == "")
            {
                MessageBox.Show("Enter Pin and Confirm Pin number");
            }
            else if (!long.TryParse(Pin1.Text, out _))
            {
                MessageBox.Show("Pin must be numeric");
            }
            else if (Pin1.Text.Length != 4 || Pin2.Text.Length != 4)
            {
                MessageBox.Show("Pin must be exactly 4 digits");
            }
            else if (Pin2.Text != Pin1.Text)
            {
                MessageBox.Show("New Pin and Confirm Pin are different");
            }
            else
            {
                //newBalance = oldBalance + Convert.ToInt32(Deposits.Text);
                try
                {
                    conn.Open();
                    string query = "Update AccoutTable set Pin = " + Pin1.Text + " where AccoutNumber ='" + Acc + "'";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Pin Change Successfully ");
                    conn.Close();
                    login log = new login();
                    log.Show();
                    this.Hide();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }

            }
        }

        private void Changepin_Load(object sender, EventArgs e)
        {

        }

        private void Changepin_Load_1(object sender, EventArgs e)
        {

        }

        private void Pin1_TextChanged(object sender, EventArgs e)
        {
            string input = Pin1.Text.Trim(); // Assuming textBox3 is the account number textbox

            if (string.IsNullOrWhiteSpace(input))
            {
                errorpi1.Text = "pin is required";
            }
            else if (!long.TryParse(input, out _)) // Use long for 11 digits
            {
                errorpi1.Text = "pin must be numeric";
            }
            else if (input.Length != 4)
            {
                errorpi1.Text = "Pin must be exactly 4 digits";
            }
            else
            {
                errorpi1.Text = "";
            }
        }

        private void Pin2_TextChanged(object sender, EventArgs e)
        {
            string input = Pin2.Text.Trim(); 

            if (string.IsNullOrWhiteSpace(input))
            {
                errorpi2.Text = "pin is required";
            }
            else if (!long.TryParse(input, out _))
            {
                errorpi2.Text = "pin must be numeric";
            }
            else if (input.Length != 4)
            {
                errorpi2.Text = "Pin must be exactly 4 digits";
            }
            else
            {
                errorpi2.Text = "";
            }
        }
    }
}
