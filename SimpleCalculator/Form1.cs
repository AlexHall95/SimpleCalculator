using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double num1 = Convert.ToInt32(textBox1.Text);
            double num2 = Convert.ToInt32(textBox2.Text);
            if (additionRdBtn.Checked == true)
            {
                double result = num1 + num2;
                textBox3.Text = Convert.ToString(result);
            }
            else if(subtractRdBtn.Checked == true)
            {
                double result = num1 - num2;
                textBox3.Text = Convert.ToString(result);
            }
            else if (multRdBtn.Checked == true)
            {
                double result = num1 * num2;
                textBox3.Text = Convert.ToString(result);
            }
            else if (divideRdBtn.Checked == true)
            {
                double result = num1 / num2;
                textBox3.Text = Convert.ToString(result);
            }
            else
            {
             double result = 1;
             for(int i = 1; i <= num2; i++)
                {
                   result *= num1; 
                }
             textBox3.Text = Convert.ToString(result);
            }
        }
    }
}
