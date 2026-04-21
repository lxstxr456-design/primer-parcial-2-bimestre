using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace primer_parcial_2_bimestre
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (textBox1.Text == "")
            {
                MessageBox.Show("ERROR, ingrese un numero en el primer campo.");
            }

            if (textBox1.Text == "")
            {
                MessageBox.Show("ERROR, ingrese un numero en el primer campo.");
            }

            //checar si lo ingresado es un numero

            double num1, num2;

            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("ERROR, ingrese un numero valido en el primer campo.");
                return;
            }

            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("ERROR, ingrese un numero valido en el segundo campo.");
                return;
            }



            double resultado = num1 + num2;

            label4.Text = resultado.ToString();

        }




       
      

      

        

        private void button2_Click(object sender, EventArgs e)
        {
            // checar si lo ingresado es un numero

            double num1, num2;

            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("ERROR, ingrese un numero valido en el primer campo.");
                return;
            }

            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("ERROR, ingrese un numero valido en el segundo campo.");
                return;
            }

            double resultado2 = num1 - num2;

            label5.Text = resultado2.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double num1, num2;

            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("ERROR, ingrese un numero valido en el primer campo.");
                return;
            }

            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("ERROR, ingrese un numero valido en el segundo campo.");
                return;
            }

            double resultado3 = num1 * num2;

            label6.Text = resultado3.ToString();
        
        }

        private void button4_Click(object sender, EventArgs e)
        {
            double num1, num2;

            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("ERROR, ingrese un numero valido en el primer campo.");
                return;
            }

            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("ERROR, ingrese un numero valido en el segundo campo.");
                return;
            }

            double resultado4 = num1 / num2;

            label7.Text = resultado4.ToString();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            double num1, num2;
            if (double.TryParse(textBox1.Text, out num1) && double.TryParse(textBox2.Text, out num2))
            {
                double resultado5 = Math.Pow(num1, num2);
                label8.Text = resultado5.ToString();
            }
            else
            {
                MessageBox.Show("ERROR, ingrese un numero valido en ambos campos.");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            double num1, num2;

            if (!double.TryParse(textBox1.Text, out num1))
            {
                MessageBox.Show("ERROR, ingrese un numero valido en el primer campo.");
                return;
            }

            if (!double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("ERROR, ingrese un numero valido en el segundo campo.");
                return;
            }

            double resultado6 = Math.Sqrt(num1);

            label9.Text = resultado6.ToString();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

        
    

