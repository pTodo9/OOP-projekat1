using System;
using System.Collections.Generic;
using System.Text;
using System.Media;
namespace OOP_projekat1
{
    internal class Igrica
    {
        public int kameraSirina;
        public int kameraVisina;
        public int svetSirina;
        public int svetVisina;

        public float kameraX;
        public float kameraY;

        public Igrac Igrac;
        public List<Neprijatelj> Neprijatelji = new List<Neprijatelj>();
        public List<Metak> Meci = new List<Metak>();

        public int Skor = 0;
        public bool krajIgre = false;

        private Random random = new Random();
        private int ticks = 0;          // duzina igre
        private int spawnTimer = 0;     // broji do sledeceg enemya
        private int spawnCekaj = 90;    //smanjuje se vremenom
        private int pucCekaj = 0;

        private Font hudFont = new Font("Arial", 14, FontStyle.Bold);
        private Font velikiFont = new Font("Arial", 40, FontStyle.Bold);
        private Font maliFont = new Font("Arial", 16, FontStyle.Regular);

        private Brush posiviCetka = new SolidBrush(Color.FromArgb(160, 0, 0, 0));
        private Pen iviceOlovka = new Pen(Color.Gray, 4);
        private TextureBrush podCetka;

        private SoundPlayer pucZvuk = new SoundPlayer(Properties.Resources.puc);
        private SoundPlayer duhSmrtZvuk = new SoundPlayer(Properties.Resources.duhSmrt);


        public Igrica(int ekranSirina, int ekranVisina, int svetSirina, int svetVisina)
        {
            kameraSirina = ekranSirina;
            kameraVisina = ekranVisina;
            this.svetSirina = svetSirina;
            this.svetVisina = svetVisina;

            podCetka = new TextureBrush(Properties.Resources.pod);
            podCetka.ScaleTransform(3, 3);

            Igrac = new Igrac(svetSirina / 2f, svetVisina / 2f);
            UpdateKamera();
        }

        private void UpdateKamera()
        {
            kameraX = Igrac.X - kameraSirina / 2f;
            kameraY = Igrac.Y - kameraVisina / 2f;

            float maxX = Math.Max(0, svetSirina - kameraSirina);
            float maxY = Math.Max(0, svetVisina - kameraVisina);

            if (kameraX < 0) kameraX = 0;
            if (kameraY < 0) kameraY = 0;
            if (kameraX > maxX) kameraX = maxX;
            if (kameraY > maxY) kameraY = maxY;
        }

        public void Update(bool gore, bool dole, bool levo, bool desno, bool puca, int mouseX, int mouseY)
        {
            if (krajIgre)
            {
                return;
            }

            ticks++;

            //kretanje igraca
            float dx = 0;
            float dy = 0;
            if (levo) dx -= 1;
            if (desno) dx += 1;
            if (gore) dy -= 1;
            if (dole) dy += 1;
            Igrac.Pomeri(dx, dy, svetSirina, svetVisina);
            Igrac.Update();

            UpdateKamera();

            // pucanje
            // pozicija u svetu = pozicija kamere + pozicija misa
            float svetMouseX = mouseX + kameraX;
            float svetMouseY = mouseY + kameraY;

            if (pucCekaj > 0)
            {
                pucCekaj--;
            }
            if (puca && pucCekaj == 0)
            {
                Puc(svetMouseX, svetMouseY);
                pucZvuk.Play();
                pucCekaj = 12;
            }

            // Meci
            for (int i = Meci.Count - 1; i >= 0; i--)
            {
                Meci[i].Update();
                if (Meci[i].vanEkrana(svetSirina, svetVisina))
                {
                    Meci.RemoveAt(i);
                }
            }

            // spawnuje
            spawnTimer++;
            if (spawnTimer >= spawnCekaj)
            {
                SpawnNeprijatelj();
                spawnTimer = 0;
            }
            if (ticks % 300 == 0 && spawnCekaj > 18)
            {
                spawnCekaj -= 6;
            }

            // neprijatelji
            foreach (Neprijatelj neprijatelj in Neprijatelji)
            {
                neprijatelj.IdiPrema(Igrac.X, Igrac.Y);
            }

            ProveriKolizije();

            if (Igrac.jeMrtav)
            {
                krajIgre = true;
            }
        }

        private void Puc(float klikX, float klikY)
        {
            Meci.Add(new Metak(Igrac.X, Igrac.Y, klikX, klikY));
        }

        private void SpawnNeprijatelj()
        {
            //malo van kamere igraca
            float x;
            float y;
            int razmak = 40;
            int strana = random.Next(4);
            if (strana == 0)      // iznad
            {
                x = kameraX + random.Next(kameraSirina);
                y = kameraY - razmak;
            }
            else if (strana == 1) // ispod
            {
                x = kameraX + random.Next(kameraSirina);
                y = kameraY + kameraVisina + razmak;
            }
            else if (strana == 2) // levo
            {
                x = kameraX - razmak;
                y = kameraY + random.Next(kameraVisina);
            }
            else                // desno
            {
                x = kameraX + kameraSirina + razmak;
                y = kameraY + random.Next(kameraVisina);
            }

            // tip
            int r = random.Next(100);
            NeprijateljTip tip;
            if (ticks > 20 * 60 && r >= 85)
            {
                tip = NeprijateljTip.Tenk;
            }
            else if (r >= 60)
            {
                tip = NeprijateljTip.Brzi;
            }
            else
            {
                tip = NeprijateljTip.Normalan;
            }

            Neprijatelji.Add(new Neprijatelj(x, y, tip));
        }

        private void ProveriKolizije()
        {
            // metak vs neprijatelj
            for (int i = Meci.Count - 1; i >= 0; i--)
            {
                for (int j = Neprijatelji.Count - 1; j >= 0; j--)
                {
                    if (Meci[i].Ivice().IntersectsWith(Neprijatelji[j].Ivice()))
                    {
                        Neprijatelji[j].primiDamage(Meci[i].Damage);
                        Meci.RemoveAt(i);

                        if (Neprijatelji[j].jeMrtav)
                        {
                            Neprijatelji.RemoveAt(j);
                            duhSmrtZvuk.Play();
                            Skor++;
                        }

                        break;
                    }
                }
            }

            // neprijatelj vs igrac
            foreach (Neprijatelj enemy in Neprijatelji)
            {
                if (enemy.Ivice().IntersectsWith(Igrac.Ivice()))
                {
                    Igrac.primiDamage(enemy.Damage);
                }
            }
        }

        public void Crtaj(Graphics g)
        {
            g.Clear(Color.FromArgb(10, 10, 15));

            g.TranslateTransform(-kameraX, -kameraY); //pomera koordinatni sistem na pocetak sveta sa gornjeg levog ugla kamere

            CrtajPozadinu(g);

            foreach (Neprijatelj neprijatelj in Neprijatelji)
            {
                neprijatelj.Crtaj(g);
            }

            foreach (Metak metak in Meci)
            {
                metak.Crtaj(g);
            }

            Igrac.Crtaj(g);

            g.ResetTransform(); //vraca nazad na normalni koordinatni sistem

            CrtajHUD(g);

            if (krajIgre)
            {
                CrtajKrajIgre(g);
            }
        }

        private void CrtajPozadinu(Graphics g)
        {
            g.FillRectangle(podCetka, 0, 0, svetSirina, svetVisina);
            g.DrawRectangle(iviceOlovka, 0, 0, svetSirina, svetVisina);
        }

        private void CrtajHUD(Graphics g)
        {
            // Health bar
            int barSirina = 200;
            int barVisina = 20;
            g.FillRectangle(Brushes.DimGray, 10, 10, barSirina, barVisina);

            int popunjeno = (int)(barSirina * (Math.Max(Igrac.Health, 0) / (float)Igrac.MaxHealth));
            g.FillRectangle(Brushes.Red, 10, 10, popunjeno, barVisina);
            g.DrawRectangle(Pens.White, 10, 10, barSirina, barVisina);

            int s = ticks / 60;
            g.DrawString("Skor: " + Skor, hudFont, Brushes.White, 10, 36);
            g.DrawString("Vreme: " + s + "s", hudFont, Brushes.White, 10, 62);
        }

        private void CrtajKrajIgre(Graphics g)
        {
            g.FillRectangle(posiviCetka, 0, 0, kameraSirina, kameraVisina);

            string a = "KRAJ IGRE";
            string statovi = "Skor: " + Skor + "   Preziveo: " + (ticks / 60) + "s";
            string restart = "Klikni R da restartujes";

            float sredina = kameraSirina / 2f;

            g.DrawString(a, velikiFont, Brushes.Red, sredina - 154, kameraVisina / 2f - 70);
            g.DrawString(statovi, maliFont, Brushes.White, sredina - 118, kameraVisina / 2f);
            g.DrawString(restart, maliFont, Brushes.White, sredina - 107, kameraVisina / 2f + 35);
        }
    }

}
