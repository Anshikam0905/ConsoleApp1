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
    public partial class Fast_Cash : Form
    {
        public Fast_Cash()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\lenovo\Documents\ATMDB.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;Encrypt=False;");
        string Acc = login.accountNum;
        int bal , newBalance,amount =0;
        public void GetBalance()
        {
            conn.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select Balance from AccoutTable where AccoutNumber = '" + Acc + "'", conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            Balance.Text = "Balance Rs. " + dt.Rows[0][0].ToString();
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
                string query = "INSERT INTO TransTable VALUES('" + Acc + "', '" + transectionType + "', " + amount  + " , '" + DateTime.Today.ToString() + "' )";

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
        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            hom Home = new hom();
            Home.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(bal < 100)
            {
                MessageBox.Show("Balance can`t be negative");
            }
            else
            {
                amount = 100;
                newBalance = bal - 100;
                try
                {
                    conn.Open();
                    string query = "Update AccoutTable set Balance = " + newBalance + " where AccoutNumber ='" + Acc + "'";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Amount Successfully Withdraw ");
                    conn.Close();
                    AddTransection();
                    login log = new login();
                    log.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (bal < 500)
            {
                MessageBox.Show("Balance can`t be negative");
            }
            else
            {
                amount = 500;
                newBalance = bal - 500;
                try
                {
                    conn.Open();
                    string query = "Update AccoutTable set Balance = " + newBalance + " where AccoutNumber ='" + Acc + "'";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Amount Successfully Withdraw ");
                    conn.Close();
                    AddTransection();
                    login log = new login();
                    log.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (bal < 1000)
            {
                MessageBox.Show("Balance can`t be negative");
            }
            else
            {
                amount = 1000;
                newBalance = bal - 1000;
                try
                {
                    conn.Open();
                    string query = "Update AccoutTable set Balance = " + newBalance + " where AccoutNumber ='" + Acc + "'";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Amount Successfully Withdraw ");
                    conn.Close();
                    AddTransection();
                    login log = new login();
                    log.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (bal < 2000)
            {
                MessageBox.Show("Balance can`t be negative");
            }
            else
            {
                amount = 2000;
                newBalance = bal - 2000;
                try
                {
                    conn.Open();
                    string query = "Update AccoutTable set Balance = " + newBalance + " where AccoutNumber ='" + Acc + "'";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Amount Successfully Withdraw ");
                    conn.Close();
                    AddTransection();
                    login log = new login();
                    log.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (bal < 5000)
            {
                MessageBox.Show("Balance can`t be negative");
            }
            else
            {
                amount = 5000;
                newBalance = bal - 5000;
                try
                {
                    conn.Open();
                    string query = "Update AccoutTable set Balance = " + newBalance + " where AccoutNumber ='" + Acc + "'";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Amount Successfully Withdraw ");
                    conn.Close();
                    AddTransection();
                    login log = new login();
                    log.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (bal < 10000)
            {
                MessageBox.Show("Balance can`t be negative");
            }
            else
            {
                amount = 10000;
                newBalance = bal - 10000;
                try
                {
                    conn.Open();
                    string query = "Update AccoutTable set Balance = " + newBalance + " where AccoutNumber ='" + Acc + "'";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Amount Successfully Withdraw ");
                    conn.Close();
                    AddTransection();
                    login log = new login();
                    log.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void Fast_Cash_Load(object sender, EventArgs e)
        {
            GetBalance();
        }
    }
}
