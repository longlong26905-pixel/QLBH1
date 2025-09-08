using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLBH1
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


        private void btnexit_Click(object sender, EventArgs e)
        {
            Application.Exit(); 
        }

        private void button2_Click(object sender, EventArgs e)
        {
            lblHello.Text = "Chao mung ban den voi lap trinh C#";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            lblHello.Text = "Giao dien chao mung";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
