using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConsoleApp1
{
    public partial class hom : Form
    {
        public hom()
        {
            InitializeComponent();
        }

        private void hom_Load(object sender, EventArgs e)
        {
            AcctNumtb.Text = "Account Number " + login.accountNum;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            login log = new login();
            log.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Balance bal = new Balance();
            bal.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Mini_Statement statement = new Mini_Statement();
            statement.Show();
            this.Hide();
        }

        private void AcctNumtb_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Withdraw withdraw = new Withdraw();
            withdraw.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Changepin changepin = new Changepin();
            changepin.Show();   
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Fast_Cash fast_Cash = new Fast_Cash();
            fast_Cash.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Deposit deposit = new Deposit();
            deposit.Show();
            this.Hide();
        }
    }
}
