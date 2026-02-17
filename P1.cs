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
    public partial class P1 : Form
    {
        public P1()
        {
            InitializeComponent();
        }

        private void P1_Load(object sender, EventArgs e)
        {

        }

        private void btnred_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Red;
        }

        private void btnblue_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Blue;
        }

        private void btngreen_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Green;
        }
    }
}
