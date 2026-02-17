using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forms
{
    public partial class P7 : Form
    {
        public P7()
        {
            InitializeComponent();
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            string uname = "Admin", password = "Admin123";
            if (txt_username.Text == uname && txt_password.Text == password)
            {
                MessageBox.Show("Login Successful!");
            }
            else
            {
                errorProvider1.SetError(txt_username, "Invalid username");
                txt_username.Clear();
                txt_password.Clear();
                txt_username.Focus();
            }
      
        }

        private void P7_Load(object sender, EventArgs e)
        {
            errorProvider1.Clear();
        }

        private void eye_Click(object sender, EventArgs e)
        {
            if (txt_password.PasswordChar == '*')
            {
                txt_password.PasswordChar = '\0';
            }
            else
            {
                txt_password.PasswordChar = '*';
            }
        }
    }
  }


