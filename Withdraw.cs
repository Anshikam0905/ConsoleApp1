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
    public partial class Withdraw : Form
    {
        public Withdraw()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\lenovo\Documents\ATMDB.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;Encrypt=False;");
        string Acc = login.accountNum;
        int bal;
        int  newBalance;

        public void GetBalance()
        {
            conn.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select Balance from AccoutTable where AccoutNumber = '" + Acc + "'", conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            Balance.Text = "Balance Rs. "+ dt.Rows[0][0].ToString();
            bal = Convert.ToInt32(dt.Rows[0][0].ToString());
            conn.Close();
        }
        private void AddTransection()
        {
            string transectionType = "Withdraw";
            try
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                conn.Open();
                string query = "INSERT INTO TransTable VALUES ('" + Acc + "', '" + transectionType + "', " + WithdrawAmt.Text + " , '" + DateTime.Today.ToString() + "' )";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                //MessageBox.Show("Account created successfully!");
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
        private void Withdraw_Load(object sender, EventArgs e)
        {
        GetBalance();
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

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(WithdrawAmt.Text) || !WithdrawAmt.Text.All(char.IsDigit) || Convert.ToInt32(WithdrawAmt.Text) <= 0)
            {
                MessageBox.Show("Enter a valid amount ");
            }
            else if (Convert.ToInt32(WithdrawAmt.Text) > bal)
            {
                MessageBox.Show("Balance can`t be negative ");
            }
            else
            {
                newBalance = bal - Convert.ToInt32(WithdrawAmt.Text);
                try
                {
                    conn.Open();
                    string query = "Update AccoutTable set Balance = " + newBalance + " where AccoutNumber ='" + Acc + "'";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Amount Successfully Withdraw ");
                    AddTransection();
                    conn.Close();
                  login log = new login();
                    log.Show();
                    this.Hide();
                }
                catch(Exception ex) 
                {
                    MessageBox.Show(ex.Message);
                }
                finally {
                    conn.Close();
                }

            }
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void WithdrawAmt_TextChanged(object sender, EventArgs e)
        {
            //form validation for int
            if (string.IsNullOrWhiteSpace(WithdrawAmt.Text))
            {
                errora.Text = "Amount is required";
            }
            else if (!int.TryParse(WithdrawAmt.Text, out _))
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