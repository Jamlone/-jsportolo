using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;

namespace WpfSportolok
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        class Sportolo
        {
            public string Nev { get; set; }
            public int Pontszam { get; set; }
            public string Orszag { get; set; }

            public Sportolo(string sor)
            {
                string[] t = sor.Split(';');
                Nev = t[0];
                Pontszam = int.Parse(t[1]);
                Orszag = t[2];
            }

            public override string ToString()
            {
                return $"{Nev} ({Orszag}) - {Pontszam} pont";
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            List<Sportolo> versenyzok = new List<Sportolo>();
            string fajlnev = "versenyzok.txt";

            if (!File.Exists(fajlnev))
            {
                string[] mintaSorok =
                {
                    "Hosszú Katinka;95;Magyarország",
                    "Michael Phelps;98;USA",
                    "Cseh László;92;Magyarország",
                    "Adam Peaty;88;Egyesült Királyság",
                    "Milák Kristóf;96;Magyarország"
                };

                File.WriteAllLines(fajlnev, mintaSorok, Encoding.UTF8);
            }

            foreach (string sor in File.ReadAllLines(fajlnev, Encoding.UTF8))
            {
                if (!string.IsNullOrWhiteSpace(sor))
                {
                    versenyzok.Add(new Sportolo(sor));
                }
            }

            string eredmeny = "";

            double atlag = versenyzok.Average(v => v.Pontszam);
            eredmeny += $"1. Átlagpontszám: {atlag:F2}\n";

            int magyarokSzama = versenyzok.Count(v => v.Orszag == "Magyarország");
            eredmeny += $"2. Magyar versenyzők száma: {magyarokSzama}\n";

            var gyoztes = versenyzok.OrderByDescending(v => v.Pontszam).First();
            eredmeny += $"3. Győztes: {gyoztes}\n";

            bool vanAlacsony = versenyzok.Any(v => v.Pontszam < 90);
            eredmeny += $"4. Van 90 pont alatti? {(vanAlacsony ? "Igen" : "Nem")}\n";

            var talalat = versenyzok.FirstOrDefault(v => v.Nev == "Cseh László");

            if (talalat != null)
                eredmeny += $"5. Cseh László pontszáma: {talalat.Pontszam}\n";

            var elites = versenyzok
                .Where(v => v.Pontszam >= 95)
                .Select(v => v.Nev)
                .ToList();

            File.WriteAllLines("elit_versenyzok.txt", elites, Encoding.UTF8);

            eredmeny += "\nElit versenyzők fájlba mentve!";

            txtEredmeny.Text = eredmeny;
        }
    }
}