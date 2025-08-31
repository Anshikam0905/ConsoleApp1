using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ConsoleApp1
{
    public partial class Balance : Form
    {
        public Balance()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\lenovo\Documents\ATMDB.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;Encrypt=False;");
        public void GetBalance()
        {
            conn.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select Balance from AccoutTable where AccoutNumber = '" + AccNumtb.Text +"'",conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            Balancetbl.Text = dt.Rows[0][0].ToString();
            conn.Close();
        }
        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Balance_Load(object sender, EventArgs e)
        {
            AccNumtb.Text = login.accountNum;
            GetBalance();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            hom Home = new hom();
            Home.Show();
            this.Hide();

        }
    }
}
