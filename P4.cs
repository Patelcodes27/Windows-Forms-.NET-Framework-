using System;
using System.Windows.Forms;

namespace Forms
{
    public partial class P4 : Form
    {
        public P4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = tbname.Text;
            string enrollment = tben.Text;

            string gender = "";
            if (rbmale.Checked)
                gender = "Male";
            else if (rbfemale.Checked)
                gender = "Female";

            string course = cbcourse.SelectedItem?.ToString() ?? "(none)";

            string message =
                "Name: " + name + "\n" +
                "Enrollment: " + enrollment + "\n" +
                "Gender: " + gender + "\n" +
                "Course: " + course;

            MessageBox.Show(message, "Student Information");
        }

        private void tbname_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            tbname.Clear();
            tben.Clear();
            rbmale.Checked = false;
            rbfemale.Checked = false;
            cbcourse.SelectedIndex = -1;
            tbname.Focus();
        }
    }
}
