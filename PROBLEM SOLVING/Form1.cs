using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserNameSpace;

namespace PROBLEM_SOLVING
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
       User user = new User("user123", "pass123");

        private void label3_Click(object sender, EventArgs e)
        {
            OnClick(e);
            panelforgot.Visible = true;
        }

        private void BtnLogIn_Click(object sender, EventArgs e)
        {
            string id = txtusername.Text;
            string pass = txtpassword.Text;
            if (user.Equals(id, pass))
            {
                MessageBox.Show("Login successful!");
            }
            else
            {
                MessageBox.Show("Invalid username or password. Please try again.");
            }
          
            txtpassword.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string id = txtUsername1.Text;
            string password = txtforgotpass.Text;
           if (user.User_id == id)
            {
                user.updatePassword(password);
                MessageBox.Show("Password updated successfully!");
            }
            else
            {
                MessageBox.Show("User ID not found. Please try again.");
            }
            panelforgot.Visible = false;
            txtusername.Clear();
            txtpassword.Clear();
        }
    }
}
