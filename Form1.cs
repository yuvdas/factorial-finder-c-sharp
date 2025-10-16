using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace factorial_finder
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int n = int.Parse(textBox1.Text);//converts string from textbox to integer
            int factorial = n;//saves answer to calculation
            for (int i = 0; i < n; i++)//repeats "n" number of times
            {
                factorial = factorial * (n - 1);//multiplies by itself minus 1
                n = n - 1;//reducts number by 1 to multiply by in the next loop
            }
            textBox2.Text = factorial.ToString();//displays answer
        }
    }
}
