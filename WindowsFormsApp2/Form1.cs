using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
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

        private void button1_Click(object sender, EventArgs e)
        {
            double num1, num2, num3, num4, num5;
            double.TryParse(textBox1.Text, out num1);
            double.TryParse(textBox2.Text, out num2);
            double.TryParse(textBox3.Text, out num3);
            double.TryParse(textBox4.Text, out num4);
            double.TryParse(textBox5.Text, out num5);

            label6.Text = $"Absolute Values: {Math.Abs(num1)}, {Math.Abs(num2)}, {Math.Abs(num3)}, {Math.Abs(num4)}, {Math.Abs(num5)}";

            double.TryParse(textBox1.Text, out num1);
            double.TryParse(textBox2.Text, out num2);
            double.TryParse(textBox3.Text, out num3);
            double.TryParse(textBox4.Text, out num4);
            double.TryParse(textBox5.Text, out num5);

            label7.Text = $"Square Roots: {Math.Round(Math.Sqrt(num1), 2)}, {Math.Round(Math.Sqrt(num2), 2)}, {Math.Round(Math.Sqrt(num3), 2)}, {Math.Round(Math.Sqrt(num4), 2)}, {Math.Round(Math.Sqrt(num5), 2)}";

            label8.Text = $"Floor Values:  {Math.Floor(num1)},{Math.Floor(num2)},{Math.Floor(num3)},{Math.Floor(num4)},{Math.Floor(num5)}";

            label9.Text = $"Maximum Value: {Math.Max(num1, Math.Max(num2, Math.Max(num3, Math.Max(num4, num5))))}";

            label10.Text = $"Minimum Value: {Math.Min(num1, Math.Min(num2, Math.Min(num3, Math.Min(num4, num5))))}";    
        }

           

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();       
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            label6.Text = "Absolute Values: ";
            label7.Text = "Square Roots: ";
            label8.Text = "Floor Values: ";
            label9.Text = "Maximum Value: ";
            label10.Text = "Minimum Value: ";

            textBox1.Focus();






        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();   
        }
    }
}
