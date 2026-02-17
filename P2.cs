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
    public partial class P2 : Form
    {
        public P2()
        {
            InitializeComponent();
        }

        private void btnshow_Click(object sender, EventArgs e)
        {
            labelMessage.Visible = true;
        }

        private void btnhide_Click(object sender, EventArgs e)
        {
            labelMessage.Visible = false;
        }

        private void btnenable_TextChanged(object sender, EventArgs e)
        {
            textBoxInput.Enabled = true;
        }

        private void btndisable_Click(object sender, EventArgs e)
        {
            labelMessage.Visible = false;
        }
    }
}
