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
    public partial class P3 : Form
    {
        public P3()
        {
            InitializeComponent();
        }

        private void btntoggle_Click(object sender, EventArgs e)
        {
            if (this.BackColor == Color.Yellow)
            {
                this.BackColor = Color.White;
            }
            else
            {
                this.BackColor = Color.Yellow;
            }
           
        }
    }
}
