using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Soma
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num1;
            int num2;
            num1 = int.Parse(textBox1.Text); //Converte conteudo vindo de string para INT 
            num2 = Convert.ToInt32(textBox2.Text); //Converte de vários tipos para INT
            int soma = num1 + num2;
            label4.Text = num1 + " + " + num2 + " = " + soma;

            //elemento.Text = variavel.ToString(); (Converte para String, ideal para EXIBIR
            //Outras conversões
            //double V = double.Parse(elemento.text);
            //OU double V = Convert.ToDouble(elemento.text)
            //Essa logica tambem funciona em Booelan E char, trocando apenas o que vem após o "Convert.To".

            //OPERADORES ARITIMÉTICOS
            // + Adição
            // - Subtração
            //* Multiplicação
            // / Divisão
            // % Resto da divisão

            //OPERADORES RELACIONAIS
            // > Maior que
            // >= Maior ou igual a
            // < Menor que
            // <= Menor ou igual a
            // == Igual a
            // != Diferente de


        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            label4.Text = string.Empty;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
