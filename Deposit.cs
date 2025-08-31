using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConsoleApp1
{
    public partial class Deposit : Form
    {
        public Deposit()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\lenovo\Documents\ATMDB.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;Encrypt=False;");
        string Acc = login.accountNum;

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Deposits.Text) || !Deposits.Text.All(char.IsDigit) || Convert.ToInt32(Deposits.Text) <= 0)
            {
                MessageBox.Show("Enter a valid amount");
            }
            else
            {
               newBalance=oldBalance+Convert.ToInt32(Deposits.Text);
                try
                {
                    conn.Open();
                    string query = "Update AccoutTable set Balance = " + newBalance+ " where AccoutNumber ='" + Acc + "'";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Amount Successfully Deposit ");                 
                    conn.Close();
                    AddTransection();
                    login log = new login();
                    log.Show();
                    this.Hide();
                }
                catch(Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            hom Home = new hom();
            Home.Show();
            this.Hide();
        }
        int oldBalance , newBalance;
        public void GetBalance()
        {
            conn.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select Balance from AccoutTable where AccoutNumber = '" + Acc + "'", conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            oldBalance = Convert.ToInt32(dt.Rows[0][0].ToString());
            conn.Close();
        }
        private void AddTransection()
        {
            string transectionType = "Deposit";
            try
            {
                conn.Open();
                string query = "INSERT INTO TransTable VALUES('" + Acc + "', '" + transectionType + "', " + Deposits.Text + " , '" + DateTime.Today.ToString() + "' )";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
            finally
            {
                conn.Close();
            }
            conn.Close();
        }
        private void Deposit_Load(object sender, EventArgs e)
        {
            GetBalance();

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Deposits.Text))
            {
                errora.Text = "Amount is required";
            }
            else if (!int.TryParse(Deposits.Text, out _))
            {
                errora.Text = "Amount Number must be a number";
            }

            else
            {
                errora.Text = "";
            }
        }
    }
}
