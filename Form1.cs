using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.Text.RegularExpressions;

namespace GraphicCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonClick(object sender, EventArgs e)
        {
            var currentButton = sender as Button;
            textBox1.Text += currentButton.Text;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
        }

        private void button21_Click(object sender, EventArgs e)
        {
            try
            {
                // Временная замена запятых на точки для вычислений
                string tempExpression = textBox1.Text.Replace(',', '.');

                var d = new DataTable();
                var result = d.Compute(tempExpression, "");

                // Проверяем, является ли результат бесконечностью
                if (result.ToString() == "∞" || result is double && double.IsInfinity((double)result))
                {
                    textBox1.Text = "Ошибка";
                    return;
                }

                // Преобразуем результат обратно, используя формат с запятыми
                textBox1.Text = Convert.ToDouble(result).ToString(CultureInfo.CurrentCulture);
            }
            catch
            {
                textBox1.Text = "Ошибка";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 Form2 = new Form2();
            Form2.Show();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            var str = "";
            for (int i = 0; i < textBox1.Text.Length - 1; i++)
            {
                str += textBox1.Text[i];
            }
            textBox1.Text = str;
        }

        private void button17_Click(object sender, EventArgs e)
        {
            Form3 Form3 = new Form3();
            this.Hide();
            Form3.Show();
        }
    }
}
