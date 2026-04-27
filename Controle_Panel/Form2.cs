using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Controle_Panel
{
    public partial class Form2 : Form
    {
        Form1 mainForm;


        public Form2(Form1 form)
        {
            InitializeComponent();
            mainForm = form;
        }

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            mainForm.BackColor = Color.Red;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            mainForm.Size += new Size(100, 10);
        }
    }
}
