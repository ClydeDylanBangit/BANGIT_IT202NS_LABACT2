using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BANGIT_IT202NS_LABACT2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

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

        private void textBox4_TextChanged(object sender, EventArgs e)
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

            double AbsoluteValue1 = Math.Abs(num1);
            double AbsoluteValue2 = Math.Abs(num2);
            double AbsoluteValue3 = Math.Abs(num3);
            double AbsoluteValue4 = Math.Abs(num4);
            double AbsoluteValue5 = Math.Abs(num5);

            double Sqrt1 = Math.Round(Math.Sqrt(num1),2 );
            double Sqrt2 = Math.Round(Math.Sqrt(num2), 2);
            double Sqrt3 = Math.Round(Math.Sqrt(num3), 2);
            double Sqrt4 = Math.Round(Math.Sqrt(num4), 2);
            double Sqrt5 = Math.Round(Math.Sqrt(num5), 2);

            double FloorValue1 = Math.Floor(num1);
            double FloorValue2 = Math.Floor(num2);
            double FloorValue3 = Math.Floor(num3);
            double FloorValue4 = Math.Floor(num4);
            double FloorValue5 = Math.Floor(num5);

            double Max = Math.Max(num1, Math.Max(num2, Math.Max(num3, Math.Max(num4, num5))));
            double Min = Math.Min(num1, Math.Min(num2, Math.Min(num3, Math.Min(num4, num5))));

            Resultlabel.Text =
                $"Aboslute Value: {AbsoluteValue1}, {AbsoluteValue2}, {AbsoluteValue3}, {AbsoluteValue4}, {AbsoluteValue5}\n" +
                $"Square Roots: {Sqrt1}, {Sqrt2}, {Sqrt3}, {Sqrt4}, {Sqrt5}\n" +
                $"Floor Values: {FloorValue1}, {FloorValue2}, {FloorValue3}, {FloorValue4}, {FloorValue5}\n" +
                $"Max: {Max}\n" +
                $"Min: {Min}";
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            Resultlabel.Text = "";
            textBox1.Focus();
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
