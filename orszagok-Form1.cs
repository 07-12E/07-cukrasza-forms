using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace OrszagokProjekt
{
    public partial class Form1 : Form
    {
        List<Orszag> orszagok = new List<Orszag>();

        public Form1()
        {
            InitializeComponent();
            
            comboBox1.Items.Add("legnagyobb");
            comboBox1.Items.Add("legkisebb");
            comboBox1.SelectedIndex = 0;
        }

        private void megnyitasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Szöveges fájlok (*.txt)|*.txt|Minden fájl (*.*)|*.*";
            ofd.FileName = "Orszagok.txt";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                orszagok.Clear();
                listBox1.Items.Clear();

                string[] sorok = File.ReadAllLines(ofd.FileName);
                foreach (string sor in sorok)
                {
                    if (!string.IsNullOrWhiteSpace(sor))
                    {
                        Orszag o = new Orszag(sor);
                        orszagok.Add(o);
                        listBox1.Items.Add($"{o.Nev} - {o.Nepesseg} fő ({o.Kontinens})");
                    }
                }
            }
        }

        private void btnMegszamol_Click(object sender, EventArgs e)
        {
            if (orszagok.Count == 0) return;

            int db = 0;
            if (radioButton1.Checked) 
            {
                db = orszagok.Count(x => x.Nepesseg > 10000000);
            }
            else if (radioButton2.Checked) 
            {
                db = orszagok.Count(x => x.Nepesseg <= 10000000);
            }

            textBox1.Text = db.ToString();
        }

        private void btnKiiratas_Click(object sender, EventArgs e)
        {
            if (orszagok.Count == 0) return;

            Orszag kivalasztott = null;

            if (comboBox1.SelectedItem.ToString() == "legnagyobb")
            {
                kivalasztott = orszagok.OrderByDescending(x => x.Nepesseg).First();
            }
            else if (comboBox1.SelectedItem.ToString() == "legkisebb")
            {
                kivalasztott = orszagok.OrderBy(x => x.Nepesseg).First();
            }

            if (kivalasztott != null)
            {
                MessageBox.Show($"Ország: {kivalasztott.Nev}\nNépesség: {kivalasztott.Nepesseg} fő", 
                                "Eredmény", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAtlag_Click(object sender, EventArgs e)
        {
            if (orszagok.Count == 0) return;

            double atlag = orszagok.Average(x => x.Nepesseg);
            MessageBox.Show($"Az országok átlagos népessége: {atlag:F2} fő", 
                            "Átlag népesség", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void europaiakToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (orszagok.Count == 0)
            {
                MessageBox.Show("Előbb töltsd be a fájlt!");
                return;
            }

            var europaiOrszagok = orszagok
                .Where(x => x.Kontinens.Equals("Európa", StringComparison.OrdinalIgnoreCase))
                .ToList();

            Form2 f2 = new Form2(europaiOrszagok);
            f2.Show();
        }

        private void btnKilepes_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}