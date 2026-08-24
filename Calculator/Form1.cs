using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {

        string currentInput = "";
        double result = 0;
        string operation = "";
        bool OperationPerformed = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }

        private void Evaluate()
        {
            if (OperationPerformed)
            {
                double secondNumber = double.Parse(currentInput);
                switch (operation)
                {


                    case "+":
                        result += secondNumber;
                        break;
                    case "-":
                        result -= secondNumber;
                        break;
                    case "*":
                        result *= secondNumber;
                        break;
                    case "/":
                        if (secondNumber != 0)
                        {
                            result /= secondNumber;
                        }
                        else
                        {
                            textBox1.Text = "Error: Division by zero";
                            return;
                        }
                        break;
                }
                
                textBox1.Text = result.ToString();
                currentInput = "";
                OperationPerformed = false;

            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentInput))
            {
                return; 
            }
            if (OperationPerformed)
            {
                Evaluate();
            }
            Button button = (Button)sender;
            operation = button.Text;
            result = double.Parse(currentInput);
            OperationPerformed = true;
            currentInput = "";
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentInput))
            {
                return; 
            }
            Button button = (Button)sender;
            operation = button.Text;
            result = double.Parse(currentInput);
            OperationPerformed = true;
            currentInput = "";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentInput))
            {
                return; 
            }
            Button button = (Button)sender;
            operation = button.Text;
            result = double.Parse(currentInput);
            OperationPerformed = true;
            currentInput = "";

        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentInput))
            {
                return; 
            }
            Button button = (Button)sender;
            operation = button.Text;
            result = double.Parse(currentInput);
            OperationPerformed = true;
            currentInput = "";
        }

        private void button19_Click(object sender, EventArgs e)
        {
            currentInput = "";
            result = 0;
            operation = "";
            OperationPerformed = false;
            textBox1.Text = "";
        }

        private void button18_Click(object sender, EventArgs e)
        {
            currentInput = "";
            textBox1.Text = "";
        }

        private void button17_Click(object sender, EventArgs e)
        {
            Evaluate();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            textBox1.Text = currentInput;
        }
    }


}
