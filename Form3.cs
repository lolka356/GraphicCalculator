using System;
using System.Windows.Forms;

namespace GraphicCalculator
{
    public partial class Form3 : Form
    {
        // Коэффициенты перевода в Паскали
        // Порядок: Па, кПа, бар, атм, мм рт.ст., psi
        private readonly double[] toPa = { 1, 1000, 100000, 101325, 133.322, 6894.76 };
        private readonly string[] units = { "Па", "кПа", "бар", "атм", "ммРтСт", "psi" };

        public Form3()
        {
            InitializeComponent();
        }

        private string Convert(double value, double fromFactor, double toFactor)
        {
            return (value * fromFactor / toFactor).ToString("G6");
        }

        // Па → кПа
        private void button3_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox5.Text, out double v))
                textBox1.Text = Convert(v, toPa[0], toPa[1]);
            else textBox1.Text = "Ошибка";
        }

        // кПа → бар
        private void button2_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox6.Text, out double v))
                textBox2.Text = Convert(v, toPa[1], toPa[2]);
            else textBox2.Text = "Ошибка";
        }

        // бар → атм
        private void button1_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox7.Text, out double v))
                textBox3.Text = Convert(v, toPa[2], toPa[3]);
            else textBox3.Text = "Ошибка";
        }

        // атм → мм рт.ст.
        private void button4_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox8.Text, out double v))
                textBox4.Text = Convert(v, toPa[3], toPa[4]);
            else textBox4.Text = "Ошибка";
        }

        // мм рт.ст. → psi
        private void button5_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox12.Text, out double v))
                textBox16.Text = Convert(v, toPa[4], toPa[5]);
            else textBox16.Text = "Ошибка";
        }

        // psi → Па
        private void button6_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox11.Text, out double v))
                textBox15.Text = Convert(v, toPa[5], toPa[0]);
            else textBox15.Text = "Ошибка";
        }

        // Па → атм
        private void button7_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox10.Text, out double v))
                textBox14.Text = Convert(v, toPa[0], toPa[3]);
            else textBox14.Text = "Ошибка";
        }

        // кПа → мм рт.ст.
        private void button8_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox9.Text, out double v))
                textBox13.Text = Convert(v, toPa[1], toPa[4]);
            else textBox13.Text = "Ошибка";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form1 Form1 = new Form1();
            this.Close();
            Form1.Show();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}