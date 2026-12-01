using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace OrszagokProjekt
{
    public partial class Form2 : Form
    {
        private List<Orszag> europaiak;

        public Form2(List<Orszag> europaiOrszagok)
        {
            InitializeComponent();
            this.europaiak = europaiOrszagok;

            foreach (var o in europaiak)
            {
                listBox1.Items.Add($"{o.Nev};{o.Nepesseg}");
            }

            listBox1.MouseDown += ListBox1_MouseDown;
        }

        private void ListBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                List<string> mentendoSorok = new List<string>();
                foreach (var o in europaiak)
                {
                    mentendoSorok.Add($"{o.Nev};{o.Nepesseg};{o.Kontinens}");
                }

                File.WriteAllLines("Európaiak.txt", mentendoSorok);
                MessageBox.Show("Az európai országok mentése sikeres (Európaiak.txt)!", 
                                "Mentés", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}