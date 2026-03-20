using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Preprocessors
{
    public partial class LogInForm : Form
    {
        public LogInForm()
        {
            InitializeComponent();
        }
       

       
        private void LogIn_btn_Click(object sender, EventArgs e)
        {

            //if(Username_txtbox.Text=="Shiva" && Password_txtbox.Text=="123456")
            //{
            //    // new Form().Show();

            //    this.Close();
            //}
            //else
            //{
            //    MessageBox.Show("Invaid Inputs");
            //}
            string Username = Convert.ToString(Username_txtbox.Text);
            string Password = Convert.ToString(Password_txtbox.Text);
            if(Username =="Shiva" && Password == "12345")
            {
                //LogInForm logInForm = new LogInForm();
                Form1 form1 = new Form1();
                Form form = new Form();
                form1.Show();
                this.Hide();
                
                
            }
            else
            {
                MessageBox.Show("INCORRECT USERNAME OR PASSWORD");
                Username_txtbox.Clear();
                Password_txtbox.Clear();
                Username_txtbox.Focus();
            }
        }

        private void lblclear_Click(object sender, EventArgs e)
        {
            Username_txtbox.Clear();
            Password_txtbox.Clear();
            Username_txtbox.Focus();
        }

        private void lblExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LogInForm_Load(object sender, EventArgs e)
        {

        }
    }
}
