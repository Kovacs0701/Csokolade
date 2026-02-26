using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Csokik
{
    public partial class FormMain : Form
    {
       public static BindingList<Csokolade> csokik = new BindingList<Csokolade>();
        public FormMain()
        {
            InitializeComponent();
        }

        private void megnyitásToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (StreamReader sr = new StreamReader("csokoladek.csv"))
            {
                sr.ReadLine();
                while (!sr.EndOfStream)
                {
                    string[] sor = sr.ReadLine().Split(';');
                    bool otos = false;
                    if (sor[5] == "igen")
                    {
                        otos = true;
                    }
                    else
                    {
                        otos = false;
                    }
                    bool hatos = false;
                    if (sor[6] == "igen")
                    {
                        hatos = true;
                    }
                    else
                    {
                        hatos = false;
                    }


                    csokik.Add(new Csokolade(
                        sor[0],
                        sor[1],
                        sor[2],
                        int.Parse(sor[3]),
                        double.Parse(sor[4].Replace(".", ",")), //Ár
                        otos, //Alkoholos
                        hatos //Vegan
                        ));
                }
            }
            Csokoladek_listbox.DataSource = csokik;
        }

        private void ujablakToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAdatbevitel formAdatbevitel = new FormAdatbevitel();
            formAdatbevitel.ShowDialog();

        }

        private void kilépésToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
