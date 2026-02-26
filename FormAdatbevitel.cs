using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Csokik
{
    public partial class FormAdatbevitel : Form
    {
        public FormAdatbevitel()
        {
            InitializeComponent();
        }

        private void FormAdatbevitel_Load(object sender, EventArgs e)
        {
            button1.Enabled = false;
            if (textBox1.Text != " " || textBox1.Text != "") 
            {
                button1.Enabled = true;
            }
            foreach (var item in FormMain.csokik)
            {
                if (!comboBox1.Items.Contains(item.Ketegoria))
                {
                    comboBox1.Items.Add(item.Ketegoria);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (button1.Enabled)
            {
                Csokolade cs = new Csokolade(
                    textBox1.Text,
                    textBox2.Text,
                    comboBox1.SelectedItem.ToString(),
                    int.Parse(numericUpDown1.Text),
                    (double)numericUpDown2.Value,
                    checkBox1.Checked,
                    checkBox2.Checked
                    );
                FormMain.csokik.Add(cs);
                this.Close();
            }
        }
    }
}
