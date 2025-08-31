using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ConsoleApp1
{
    public partial class Account : Form
    {
        public Account()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\lenovo\Documents\ATMDB.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;Encrypt=False;");


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Account_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            login log = new login();
            log.Show();
            this.Hide();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(AccAddress.Text))
            {
                errora.Text = "Address  must be a required ";
            }
            else
            {
                errora.Text = "";
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            //form validation for string
            if (string.IsNullOrWhiteSpace(AccName.Text))
            {
                errorn.Text = "Name is required";
            }
            else if (!AccName.Text.All(char.IsLetter))
            {
                errorn.Text = "Name must contain only letters";
            }
            else
            {
                errorn.Text = "";
            }
        }

        private void label11_Click(object sender, EventArgs e)
        {
        }

        private void AccFname_TextChanged(object sender, EventArgs e)
        {
            //form validation for string
            if (string.IsNullOrWhiteSpace(AccFname.Text))
            {
                errorf.Text = "Father`s name is required";
            }
            else if (!AccFname.Text.All(char.IsLetter))
            {
                errorf.Text = "Father`s name must contain only letters";
            }
            else
            {
                errorf.Text = "";
            }
        }

        private void errorpn_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void AccPhoneNum_TextChanged(object sender, EventArgs e)
        {
            //form validation for number
            string input = AccPhoneNum.Text.Trim(); // Assuming textBox3 is the account number textbox

            if (string.IsNullOrWhiteSpace(input))
            {
                errorpn.Text = "Phone Number is required";
            }
            else if (!long.TryParse(input, out _)) // Use long for 11 digits
            {
                errorpn.Text = "Phone Number must be numeric";
            }
            else if (input.Length != 10)
            {
                errorpn.Text = "Phone Number must be exactly 10 digits";
            }
            else
            {
                errorpn.Text = "";
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {
            int bal = 0;
            // Step 1: Read and Trim Inputs
            string accNum = Accnum.Text.Trim();
            string name = AccName.Text.Trim();
            string father = AccFname.Text.Trim();
            string address = AccAddress.Text.Trim();
            string pinText = Pin.Text.Trim();
            string occupation = Occuption.Text.Trim();
            string phone = AccPhoneNum.Text.Trim();
            string education = EducationCB.SelectedItem != null ? EducationCB.SelectedItem.ToString() : "";
            string dob = DOBdate.Text;
            int balance = 0;

            // Step 2: Validate Inputs
            //Account number
            List<string> errors = new List<string>();
            if (accNum == "")
            {
                errors.Add("Account Number is required");
            }
            else if (!accNum.All(char.IsDigit))
            {
                errors.Add("Account Number must be numeric");
            }
            else if (accNum.Length != 11)
            {
                errors.Add("Account Number must be exactly 11 digits");
            }
            //name
            if (string.IsNullOrWhiteSpace(name))
                errors.Add("Name is required.");
            else if (!name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
                errors.Add("Name should contain only letters.");
            //father`s name
            if (string.IsNullOrWhiteSpace(father))
                errors.Add("Father's Name is required.");
            else if (!father.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
                errors.Add("Father's Name should contain only letters.");
            //address 
            if (string.IsNullOrWhiteSpace(address))
                errors.Add("Address is required.");
            else if (address.Length < 5)
                errors.Add("Address must be at least 5 characters.");
            //Pin
            if (string.IsNullOrWhiteSpace(pinText))
                errors.Add("PIN is required.");
            else if (!int.TryParse(pinText, out _))
                errors.Add("PIN must be numeric.");
            else if (pinText.Length != 4)
                errors.Add("PIN must be exactly 4 digits.");
            //education
            if (string.IsNullOrWhiteSpace(education) || education == "--Select--")
                errors.Add("Please select your Education.");
            // Phone Validation
            if (string.IsNullOrWhiteSpace(phone))
                errors.Add("Phone Number is required.");
            else if (!phone.All(char.IsDigit))
                errors.Add("Phone Number must be numeric.");
            else if (phone.Length != 10)
                errors.Add("Phone Number must be 10 digits.");
            //occupation
            if (string.IsNullOrWhiteSpace(occupation))
                errors.Add("Occupation is required.");

            // Step 4: Show all errors if any
            if (errors.Count > 0)
            {
                string allErrors = string.Join("\n", errors);
                MessageBox.Show("Please fix these errors:\n\n" + allErrors);
                return; // Stop here
            }

            // Step 5: Save to database
            try
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

                conn.Open();

                string query = @"INSERT INTO AccoutTable 
            (AccoutNumber, Name,FName, Dob, Phone, Address, Eduction, Occuption, PIN, Balance) 
            VALUES 
            (@AccoutNumber, @Name, @FName, @Dob, @Phone, @Address, @Eduction, @Occuption, @Pin, @Balance)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@AccoutNumber", accNum);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@FName", father);
                cmd.Parameters.AddWithValue("@Dob", dob);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@Address", address);
                cmd.Parameters.AddWithValue("@Eduction", education);
                cmd.Parameters.AddWithValue("@Occuption", occupation);
                cmd.Parameters.AddWithValue("@Pin", pinText);
                cmd.Parameters.AddWithValue("@Balance", balance);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Account created successfully!");

                // Open login form
                login log = new login();
                log.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
       
        private void Acc_TextChanged(object sender, EventArgs e)
        {
            //form validation for number
            string input = Pin.Text.Trim(); // Assuming textBox3 is the account number textbox

            if (string.IsNullOrWhiteSpace(input))
            {
                errorpi.Text = "pin is required";
            }
            else if (!long.TryParse(input, out _)) // Use long for 11 digits
            {
                errorpi.Text = "pin must be numeric";
            }
            else if (input.Length != 4)
            {
                errorpi.Text = "Pin must be exactly 4 digits";
            }
            else
            {
                errorpi.Text = "";
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Occuption_TextChanged(object sender, EventArgs e)
        {
            //form validation for string
            if (string.IsNullOrWhiteSpace(Occuption.Text))
            {
                erroro.Text = "Occuption is required";
            }
            else if (!Occuption.Text.All(char.IsLetter))
            {
                erroro.Text = "Occuption must contain only letters";
            }
            else
            {
                erroro.Text = "";
            }

        }
        
        private void EducationCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Check if user left "--Select--"
            if (EducationCB.SelectedIndex == 0 || EducationCB.SelectedIndex == -1)
            {
                MessageBox.Show("Please select your Education.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                EducationCB.Focus();
                return;
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
