using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Windows.Forms;

namespace Profile_Settings
{
    public partial class LoginForm : Form
    {
        static string _name;
        public LoginForm()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        static public string GetName()
        { 
            return _name; 
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _name = textBox1.Text;
            this.Close();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
