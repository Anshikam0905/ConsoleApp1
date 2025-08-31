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
    public partial class Mini_Statement : Form
    {
        public Mini_Statement()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\lenovo\Documents\ATMDB.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;Encrypt=False;");
        string Acc = login.accountNum;

        //int oldBalance;
         //int newBalance;

        public void populate()
        {
            conn.Open();
            string query = "Select * from TransTable where  AccountNumber = '" + Acc + "'";
            SqlDataAdapter sda = new SqlDataAdapter(query,conn);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            miniStatement.DataSource = ds.Tables[0];
            conn.Close();
        }
        private void button8_Click(object sender, EventArgs e)
        {
            hom Home = new hom();
            Home.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void miniStatement_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Mini_Statement_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
