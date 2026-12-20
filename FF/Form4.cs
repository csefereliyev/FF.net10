using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FF
{

    public partial class Form4 : Form
    {
        public double weight;
        public double height;
        public Form4()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text, out weight) ||
                !double.TryParse(textBox2.Text, out height) ||
                 weight <= 0 || height <= 0)
            {
                MessageBox.Show("Enter a valid weight and height!");
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
