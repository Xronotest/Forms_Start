using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Profile_Settings
{
    public partial class MainForm : Form
    {
        string text;
        public MainForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoginForm newForm = new LoginForm();
            newForm.Show();
        }

        

        private void label1_Click(object sender, EventArgs e)
        {
            label1.Text = $"Привет, {LoginForm.GetName()}!";
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
