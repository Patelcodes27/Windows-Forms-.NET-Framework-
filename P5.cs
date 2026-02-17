using System;
using System.Windows.Forms;

namespace Forms
{
    public partial class P5 : Form
    {
        private double firstOperand;
        private string operation = "";

        public P5()
        {
            InitializeComponent();

            // Wire digit buttons
            button1.Click += NumberButton_Click;  // 1
            button2.Click += NumberButton_Click;  // 2
            button3.Click += NumberButton_Click;  // 3
            button6.Click += NumberButton_Click;  // 4
            button4.Click += NumberButton_Click;  // 5
            button5.Click += NumberButton_Click;  // 6
            button9.Click += NumberButton_Click;  // 7
            button8.Click += NumberButton_Click;  // 8
            button7.Click += NumberButton_Click;  // 9
            button10.Click += NumberButton_Click; // 0
            button16.Click += NumberButton_Click; // .

            // Wire operator buttons
            button12.Click += OperatorButton_Click; // +
            button13.Click += OperatorButton_Click; // -
            button14.Click += OperatorButton_Click; // *
            button15.Click += OperatorButton_Click; // /

            // Wire enter button
            button11.Click += EnterButton_Click;
        }

        private void NumberButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            textBox1.Text += btn.Text;
        }

        private void OperatorButton_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox1.Text, out double value))
            {
                firstOperand = value;
                operation = ((Button)sender).Text;
                textBox1.Clear();
            }
        }

        private void EnterButton_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox1.Text, out double secondOperand) && operation != "")
            {
                double result = 0;
                switch (operation)
                {
                    case "+": result = firstOperand + secondOperand; break;
                    case "-": result = firstOperand - secondOperand; break;
                    case "*": result = firstOperand * secondOperand; break;
                    case "/":
                        if (secondOperand != 0)
                            result = firstOperand / secondOperand;
                        else
                        {
                            textBox2.Text = "Error";
                            return;
                        }
                        break;
                }
                textBox2.Text = result.ToString();
                textBox1.Clear();
                operation = "";
            }
        }

        // Designer-wired stubs
        private void button1_Click(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}
