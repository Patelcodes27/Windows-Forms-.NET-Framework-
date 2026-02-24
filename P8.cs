using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forms
{
    public partial class P8 : Form
    {
        public P8()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtItem.Text == "")
            {
                MessageBox.Show("Please enter an item");
                return;
            }

            listBoxItems.Items.Add(txtItem.Text);
            txtItem.Clear();
            txtItem.Focus();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if(listBoxItems.SelectedItems != null)
            {
                listBoxItems.Items.RemoveAt(listBoxItems.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Please select an item to remove");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            listBoxItems.Items.Clear();
        }
    }
}
