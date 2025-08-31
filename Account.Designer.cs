namespace ConsoleApp1
{
    partial class Account
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.EducationCB = new System.Windows.Forms.ComboBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.Accnum = new System.Windows.Forms.TextBox();
            this.AccName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.AccFname = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.AccAddress = new System.Windows.Forms.TextBox();
            this.Pin = new System.Windows.Forms.TextBox();
            this.Occuption = new System.Windows.Forms.TextBox();
            this.AccPhoneNum = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.DOBdate = new System.Windows.Forms.DateTimePicker();
            this.panel2 = new System.Windows.Forms.Panel();
            this.login = new System.Windows.Forms.Button();
            this.Submit = new System.Windows.Forms.Button();
            this.errora = new System.Windows.Forms.Label();
            this.errorn = new System.Windows.Forms.Label();
            this.errorf = new System.Windows.Forms.Label();
            this.errorac = new System.Windows.Forms.Label();
            this.errorpn = new System.Windows.Forms.Label();
            this.errored = new System.Windows.Forms.Label();
            this.erroro = new System.Windows.Forms.Label();
            this.errorpi = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Teal;
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Location = new System.Drawing.Point(-2, -2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(982, 113);
            this.panel1.TabIndex = 0;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Red;
            this.label10.Location = new System.Drawing.Point(864, 33);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(52, 52);
            this.label10.TabIndex = 1;
            this.label10.Text = "X";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.Teal;
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Font = new System.Drawing.Font("Microsoft YaHei", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.ForeColor = System.Drawing.SystemColors.Window;
            this.textBox1.Location = new System.Drawing.Point(99, 26);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(615, 59);
            this.textBox1.TabIndex = 0;
            this.textBox1.Text = "ATM Management System ";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Teal;
            this.label1.Location = new System.Drawing.Point(55, 131);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(257, 37);
            this.label1.TabIndex = 1;
            this.label1.Text = "Account Number";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // EducationCB
            // 
            this.EducationCB.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EducationCB.FormattingEnabled = true;
            this.EducationCB.Items.AddRange(new object[] {
            "Graduate",
            "Non Graduate",
            "Post Graduate"});
            this.EducationCB.Location = new System.Drawing.Point(558, 271);
            this.EducationCB.Name = "EducationCB";
            this.EducationCB.Size = new System.Drawing.Size(356, 45);
            this.EducationCB.TabIndex = 2;
            this.EducationCB.Text = "--Select --";
            this.EducationCB.SelectedIndexChanged += new System.EventHandler(this.EducationCB_SelectedIndexChanged);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // Accnum
            // 
            this.Accnum.Font = new System.Drawing.Font("Microsoft YaHei", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Accnum.Location = new System.Drawing.Point(52, 171);
            this.Accnum.Name = "Accnum";
            this.Accnum.Size = new System.Drawing.Size(356, 50);
            this.Accnum.TabIndex = 3;
            this.Accnum.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // AccName
            // 
            this.AccName.Font = new System.Drawing.Font("Microsoft YaHei", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AccName.Location = new System.Drawing.Point(51, 270);
            this.AccName.Name = "AccName";
            this.AccName.Size = new System.Drawing.Size(357, 50);
            this.AccName.TabIndex = 5;
            this.AccName.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Teal;
            this.label2.Location = new System.Drawing.Point(56, 231);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 37);
            this.label2.TabIndex = 4;
            this.label2.Text = "Name";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // AccFname
            // 
            this.AccFname.Font = new System.Drawing.Font("Microsoft YaHei", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AccFname.Location = new System.Drawing.Point(52, 373);
            this.AccFname.Name = "AccFname";
            this.AccFname.Size = new System.Drawing.Size(356, 50);
            this.AccFname.TabIndex = 7;
            this.AccFname.TextChanged += new System.EventHandler(this.AccFname_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Teal;
            this.label3.Location = new System.Drawing.Point(56, 333);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(216, 37);
            this.label3.TabIndex = 8;
            this.label3.Text = "Father`s name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Teal;
            this.label4.Location = new System.Drawing.Point(560, 329);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(177, 37);
            this.label4.TabIndex = 9;
            this.label4.Text = "Occupation";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Teal;
            this.label5.Location = new System.Drawing.Point(55, 436);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(132, 37);
            this.label5.TabIndex = 10;
            this.label5.Text = "Address";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft YaHei", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Teal;
            this.label6.Location = new System.Drawing.Point(560, 131);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(61, 37);
            this.label6.TabIndex = 11;
            this.label6.Text = "Pin";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // AccAddress
            // 
            this.AccAddress.Font = new System.Drawing.Font("Microsoft YaHei", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AccAddress.Location = new System.Drawing.Point(52, 476);
            this.AccAddress.Multiline = true;
            this.AccAddress.Name = "AccAddress";
            this.AccAddress.Size = new System.Drawing.Size(356, 134);
            this.AccAddress.TabIndex = 12;
            this.AccAddress.TextChanged += new System.EventHandler(this.textBox6_TextChanged);
            // 
            // Pin
            // 
            this.Pin.Font = new System.Drawing.Font("Microsoft YaHei", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Pin.Location = new System.Drawing.Point(558, 171);
            this.Pin.Name = "Pin";
            this.Pin.Size = new System.Drawing.Size(356, 50);
            this.Pin.TabIndex = 13;
            this.Pin.TextChanged += new System.EventHandler(this.Acc_TextChanged);
            // 
            // Occuption
            // 
            this.Occuption.Font = new System.Drawing.Font("Microsoft YaHei", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Occuption.Location = new System.Drawing.Point(558, 369);
            this.Occuption.Name = "Occuption";
            this.Occuption.Size = new System.Drawing.Size(356, 50);
            this.Occuption.TabIndex = 14;
            this.Occuption.TextChanged += new System.EventHandler(this.Occuption_TextChanged);
            // 
            // AccPhoneNum
            // 
            this.AccPhoneNum.Font = new System.Drawing.Font("Microsoft YaHei", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AccPhoneNum.Location = new System.Drawing.Point(558, 471);
            this.AccPhoneNum.Name = "AccPhoneNum";
            this.AccPhoneNum.Size = new System.Drawing.Size(356, 50);
            this.AccPhoneNum.TabIndex = 15;
            this.AccPhoneNum.TextChanged += new System.EventHandler(this.AccPhoneNum_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft YaHei", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Teal;
            this.label7.Location = new System.Drawing.Point(560, 231);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(156, 37);
            this.label7.TabIndex = 16;
            this.label7.Text = "Education";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft YaHei", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Teal;
            this.label8.Location = new System.Drawing.Point(560, 431);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(105, 37);
            this.label8.TabIndex = 17;
            this.label8.Text = "Phone";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft YaHei", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Teal;
            this.label9.Location = new System.Drawing.Point(572, 536);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(81, 37);
            this.label9.TabIndex = 18;
            this.label9.Text = "DOB";
            // 
            // DOBdate
            // 
            this.DOBdate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.DOBdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DOBdate.Location = new System.Drawing.Point(558, 577);
            this.DOBdate.Name = "DOBdate";
            this.DOBdate.Size = new System.Drawing.Size(356, 44);
            this.DOBdate.TabIndex = 200;
            this.DOBdate.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Teal;
            this.panel2.Location = new System.Drawing.Point(-2, 698);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(982, 85);
            this.panel2.TabIndex = 201;
            // 
            // login
            // 
            this.login.BackColor = System.Drawing.Color.Teal;
            this.login.Font = new System.Drawing.Font("Microsoft YaHei", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.login.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.login.Location = new System.Drawing.Point(241, 637);
            this.login.Name = "login";
            this.login.Size = new System.Drawing.Size(209, 58);
            this.login.TabIndex = 202;
            this.login.Text = "Submit";
            this.login.UseVisualStyleBackColor = false;
            this.login.Click += new System.EventHandler(this.button1_Click);
            // 
            // Submit
            // 
            this.Submit.BackColor = System.Drawing.Color.Teal;
            this.Submit.Font = new System.Drawing.Font("Microsoft YaHei", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Submit.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Submit.Location = new System.Drawing.Point(493, 634);
            this.Submit.Name = "Submit";
            this.Submit.Size = new System.Drawing.Size(209, 58);
            this.Submit.TabIndex = 203;
            this.Submit.Text = "Login";
            this.Submit.UseVisualStyleBackColor = false;
            this.Submit.Click += new System.EventHandler(this.button2_Click);
            // 
            // errora
            // 
            this.errora.AutoSize = true;
            this.errora.ForeColor = System.Drawing.Color.Red;
            this.errora.Location = new System.Drawing.Point(58, 613);
            this.errora.Name = "errora";
            this.errora.Size = new System.Drawing.Size(0, 20);
            this.errora.TabIndex = 204;
            // 
            // errorn
            // 
            this.errorn.AutoSize = true;
            this.errorn.ForeColor = System.Drawing.Color.Red;
            this.errorn.Location = new System.Drawing.Point(58, 323);
            this.errorn.Name = "errorn";
            this.errorn.Size = new System.Drawing.Size(0, 20);
            this.errorn.TabIndex = 205;
            // 
            // errorf
            // 
            this.errorf.AutoSize = true;
            this.errorf.ForeColor = System.Drawing.Color.Red;
            this.errorf.Location = new System.Drawing.Point(58, 426);
            this.errorf.Name = "errorf";
            this.errorf.Size = new System.Drawing.Size(0, 20);
            this.errorf.TabIndex = 206;
            this.errorf.Click += new System.EventHandler(this.label11_Click);
            // 
            // errorac
            // 
            this.errorac.AutoSize = true;
            this.errorac.ForeColor = System.Drawing.Color.Red;
            this.errorac.Location = new System.Drawing.Point(59, 224);
            this.errorac.Name = "errorac";
            this.errorac.Size = new System.Drawing.Size(0, 20);
            this.errorac.TabIndex = 207;
            // 
            // errorpn
            // 
            this.errorpn.AutoSize = true;
            this.errorpn.ForeColor = System.Drawing.Color.Red;
            this.errorpn.Location = new System.Drawing.Point(563, 524);
            this.errorpn.Name = "errorpn";
            this.errorpn.Size = new System.Drawing.Size(0, 20);
            this.errorpn.TabIndex = 208;
            this.errorpn.Click += new System.EventHandler(this.errorpn_Click);
            // 
            // errored
            // 
            this.errored.AutoSize = true;
            this.errored.ForeColor = System.Drawing.Color.Red;
            this.errored.Location = new System.Drawing.Point(561, 319);
            this.errored.Name = "errored";
            this.errored.Size = new System.Drawing.Size(0, 20);
            this.errored.TabIndex = 209;
            // 
            // erroro
            // 
            this.erroro.AutoSize = true;
            this.erroro.ForeColor = System.Drawing.Color.Red;
            this.erroro.Location = new System.Drawing.Point(563, 422);
            this.erroro.Name = "erroro";
            this.erroro.Size = new System.Drawing.Size(0, 20);
            this.erroro.TabIndex = 210;
            // 
            // errorpi
            // 
            this.errorpi.AutoSize = true;
            this.errorpi.ForeColor = System.Drawing.Color.Red;
            this.errorpi.Location = new System.Drawing.Point(561, 224);
            this.errorpi.Name = "errorpi";
            this.errorpi.Size = new System.Drawing.Size(0, 20);
            this.errorpi.TabIndex = 211;
            this.errorpi.Click += new System.EventHandler(this.label16_Click);
            // 
            // Account
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(961, 724);
            this.Controls.Add(this.errorpi);
            this.Controls.Add(this.erroro);
            this.Controls.Add(this.errored);
            this.Controls.Add(this.errorpn);
            this.Controls.Add(this.errorac);
            this.Controls.Add(this.errorf);
            this.Controls.Add(this.errorn);
            this.Controls.Add(this.errora);
            this.Controls.Add(this.Submit);
            this.Controls.Add(this.login);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.DOBdate);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.AccPhoneNum);
            this.Controls.Add(this.Occuption);
            this.Controls.Add(this.Pin);
            this.Controls.Add(this.AccAddress);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.AccFname);
            this.Controls.Add(this.AccName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Accnum);
            this.Controls.Add(this.EducationCB);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Account";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Account";
            this.Load += new System.EventHandler(this.Account_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox EducationCB;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.TextBox Accnum;
        private System.Windows.Forms.TextBox AccFname;
        private System.Windows.Forms.TextBox AccName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox AccAddress;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox Pin;
        private System.Windows.Forms.TextBox Occuption;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox AccPhoneNum;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker DOBdate;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button Submit;
        private System.Windows.Forms.Button login;
        private System.Windows.Forms.Label errora;
        private System.Windows.Forms.Label errorn;
        private System.Windows.Forms.Label errorf;
        private System.Windows.Forms.Label errorpi;
        private System.Windows.Forms.Label erroro;
        private System.Windows.Forms.Label errored;
        private System.Windows.Forms.Label errorpn;
        private System.Windows.Forms.Label errorac;
        private System.Windows.Forms.Label label10;
    }
}