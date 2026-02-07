using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Instant_Math_Analyzer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void labelResult_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            double num1, num2, num3, num4, num5;

            double.TryParse(textBox1.Text, out num1);
            double.TryParse(textBox2.Text, out num2);
            double.TryParse(textBox3.Text, out num3);
            double.TryParse(textBox4.Text, out num4);
            double.TryParse(textBox5.Text, out num5);

            double abs1 = Math.Abs(num1);
            double abs2 = Math.Abs(num2);
            double abs3 = Math.Abs(num3);
            double abs4 = Math.Abs(num4);
            double abs5 = Math.Abs(num5);

            double sRoot1 = Math.Round(Math.Sqrt(num1), 2);
            double sRoot2 = Math.Round(Math.Sqrt(num2), 2);
            double sRoot3 = Math.Round(Math.Sqrt(num3), 2);
            double sRoot4 = Math.Round(Math.Sqrt(num4), 2);
            double sRoot5 = Math.Round(Math.Sqrt(num5), 2);

            double fVal1 = Math.Floor(num1);
            double fVal2 = Math.Floor(num2);
            double fVal3 = Math.Floor(num3);
            double fVal4 = Math.Floor(num4);
            double fVal5 = Math.Floor(num5);

            double[] numbers = { num1, num2, num3, num4, num5 };
            double max = numbers.Max();
            double min = numbers.Min();

            labelResult.Text = $"Analyzation Result:\n" +
                               $"Absolute Value: {abs1}, {abs2}, {abs3}, {abs4}, {abs5}\n" +
                               $"Square Root: {sRoot1}, {sRoot2}, {sRoot3}, {sRoot4}, {sRoot5} \n" +
                               $"Floor Value: {fVal1}, {fVal2}, {fVal3}, {fVal4}, {fVal5}\n" +
                               $"Minimum: {min}\n" +
                               $"Maximum: {max}";
        }


        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox1.Focus();

            }
        }
}
