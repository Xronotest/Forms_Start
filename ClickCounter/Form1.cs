using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ClickCounter
{
    public partial class btnClick : Form
    {
        int count = 0;
        public btnClick()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            count ++;
            lblCounter.Text = count.ToString();
            if (count == 10)
            {
                lblCounter.ForeColor = Color.Red;
            }
            else if (count == 20)
            {
                lblCounter.ForeColor = Color.Green;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            count = 0;
            lblCounter.ForeColor = Color.Black;
            lblCounter.Text = count.ToString();
        }

        private void lblCounter_Click(object sender, EventArgs e)
        {
            
        }

    }
}
