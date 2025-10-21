using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bmi_____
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

        private void button1_Click(object sender, EventArgs e)
        {
            double a=double.Parse(textBox1.Text);
            double b=double.Parse(textBox2.Text);
            double c = 0;
            double d = 0;
            c =a*a ;
            d = b / c;
            textBox3.Text=d.ToString();
        }
    }
}
