using System;
using System.Windows.Forms;

namespace Forms
{
    public partial class P6 : Form
    {
        public P6()
        {
            InitializeComponent();
            radioButton1.Checked = true; // default to C -> F
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter a temperature value.");
                textBox1.Focus();
                return;
            }

            if (!double.TryParse(textBox1.Text, out double input))
            {
                MessageBox.Show("Only numbers are allowed.");
                textBox1.Clear();
                textBox1.Focus();
                return;
            }

            double result;

            if (radioButton1.Checked)
            {
                result = (input * 9 / 5) + 32; // C -> F
                MessageBox.Show($"Result: {result:F2} °F");
            }
            else if (radioButton2.Checked)
            {
                result = (input - 32) * 5 / 9; // F -> C
                MessageBox.Show($"Result: {result:F2} °C");
            }
            else
            {
                MessageBox.Show("Please select a conversion direction.");
                return;
            }

            textBox1.Clear();
            textBox1.Focus();
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
        }
    }
}
