using lab1_Bereziuk.class_laba3;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab1_Bereziuk
{
    public partial class UnitTest : Form
    {
        public UnitTest()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                var calc = new Calculation1(
                    Convert.ToInt32(a1.Text),
                    Convert.ToInt32(b1.Text),
                    Convert.ToInt32(c1.Text));
                textBox7.Text = calc.Calculate().ToString();
            }
            catch(Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                var calc = new Calculation2(
                    Convert.ToInt32(a2.Text),
                    Convert.ToInt32(b2.Text));
                    
                textBox8.Text = calc.CountNums().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms[0];
            form.Show();
            this.Close();
        }
    }
}
