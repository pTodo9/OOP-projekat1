using System;
using System.Collections.Generic;
using System.Media;
using System.Text;

namespace OOP_projekat1
{
    internal class Igrac
    {
        public float X;
        public float Y;
        public int Sirina = 35;
        public int Visina = 49;
        public float Brzina = 3.5f;
        public int Health = 100;
        public int MaxHealth = 100;
        private int ignorisiTimer = 0;  // kad udare igraca on ignorise udarce na kratko vreme

        private static Image stojiLevo = Properties.Resources.igracStojiLevo;
        private static Image stojiDesno = Properties.Resources.igracStojiDesno;
        private static Image[] trciLevo = new Image[]{Properties.Resources.igracTrciLevo1, Properties.Resources.igracTrciLevo2};
        private static Image[] trciDesno = new Image[] { Properties.Resources.igracTrciDesno1, Properties.Resources.igracTrciDesno2 };
        private bool okrenutLevo = false;
        private bool seKrece = false;
        private int slikaIndex = 0;
        private int animacijaTimer = 0;

        private SoundPlayer udarZvuk = new SoundPlayer(Properties.Resources.udar);


        public Igrac(float x, float y)
        {
            X = x;
            Y = y;
        }

        public bool jeMrtav
        {
            get { return Health <= 0; }
        }

        public Rectangle Ivice()
        {
            return new Rectangle((int)(X - Sirina / 2f), (int)(Y - Visina / 2f), Sirina, Visina);
        }

        // dx i dy su 1 0 ili -1
        public void Pomeri(float dx, float dy, int svetSirina, int svetVisina)
        {
            float duzina = (float)Math.Sqrt(dx * dx + dy * dy);
            if (duzina > 0)
            {
                X += dx / duzina * Brzina;
                Y += dy / duzina * Brzina;
                seKrece = true;
            }
            else
            {
                seKrece = false;
            }

            if (dx < 0)
            {
                okrenutLevo = true;
            }
            else if (dx > 0)
            {
                okrenutLevo = false;
            }

            float polaSirine = Sirina / 2;
            float polaVisine = Visina / 2;
            if (X < polaSirine) X = polaSirine;
            if (Y < polaVisine) Y = polaVisine;
            if (X > svetSirina - polaSirine) X = svetSirina - polaSirine;
            if (Y > svetVisina - polaVisine) Y = svetVisina - polaVisine;
        }

        public void Update()
        {
            if (ignorisiTimer > 0)
            {
                ignorisiTimer--;
            }

            if (seKrece)
            {
                animacijaTimer++;
                if (animacijaTimer >= 8)           // menja sliku na svakih 8 tikova
                {
                    animacijaTimer = 0;
                    slikaIndex++;
                    if (slikaIndex >= trciLevo.Length)
                    {
                        slikaIndex = 0;       // posle poslednje slike ide opet prva
                    }
                }
            }
            else
            {
                slikaIndex = 0;
                animacijaTimer = 0;
            }
        }

        public void primiDamage(int dmg)
        {
            if (ignorisiTimer > 0)
            {
                return;
            }

            Health -= dmg;
            ignorisiTimer = 30;
            udarZvuk.Play();
        }

        public void Crtaj(Graphics g)
        {
            Image image;

            if (ignorisiTimer > 0 && (ignorisiTimer / 4) % 2 == 0)
            {
                return;
            }
            if (seKrece)
            {
                if (okrenutLevo) image = trciLevo[slikaIndex];
                else image = trciDesno[slikaIndex];
            }
            else
            {
                if (okrenutLevo) image = stojiLevo;
                else image = stojiDesno;
            }

            g.DrawImage(image, Ivice());
        }
    }
}
