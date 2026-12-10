using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_projekat1
{
    public enum NeprijateljTip
    {
        Normalan,
        Brzi,
        Tenk
    }

    public class Neprijatelj
    {
        public float X;
        public float Y;
        public float Sirina;
        public float Visina;
        public float Brzina;
        public int Health;
        public int Damage;
        public NeprijateljTip Tip;
        private static Image normalanLevo = Properties.Resources.duhNormalanLevo;
        private static Image normalanDesno = Properties.Resources.duhNormalanDesno;
        private static Image brziLevo = Properties.Resources.duhBrziLevo;
        private static Image brziDesno = Properties.Resources.duhBrziDesno;
        private static Image tenkLevo = Properties.Resources.duhTenkLevo;
        private static Image tenkDesno = Properties.Resources.duhTenkDesno;

        private bool okrenutLevo = true;
        public Neprijatelj(float x, float y, NeprijateljTip tip)
        {
            X = x;
            Y = y;
            Tip = tip;

            if (tip == NeprijateljTip.Normalan)
            {
                Sirina = 34;
                Visina = 40;
                Brzina = 1.8f;
                Health = 3;
                Damage = 10;
            }
            else if (tip == NeprijateljTip.Brzi)
            {
                Sirina = 26;
                Visina = 30;
                Brzina = 3.5f;
                Health = 1;
                Damage = 5;
            }
            else
            {
                Sirina = 46;
                Visina = 54;
                Brzina = 1;
                Health = 10;
                Damage = 20;
            }
        }

        public bool jeMrtav
        {
            get { return Health <= 0; }
        }

        public Rectangle Ivice()
        {
            return new Rectangle((int)(X - Sirina / 2f), (int)(Y - Visina / 2f), (int)Sirina, (int)Visina);
        }

        public void IdiPrema(float igracX, float igracY)
        {
            float dx = igracX - X;
            float dy = igracY - Y;
            float duzina = (float)Math.Sqrt(dx * dx + dy * dy);

            if (duzina > 0)
            {
                X += dx / duzina * Brzina;
                Y += dy / duzina * Brzina;
            }

            if (dx < 0)
            {
                okrenutLevo = true;
            }
            else if (dx > 0)
            {
                okrenutLevo = false;
            }
        }

        public void primiDamage(int dmg)
        {
            Health -= dmg;
        }

        public void Crtaj(Graphics g)
        {
            Image image;
            if (Tip == NeprijateljTip.Normalan)
            {
                if (okrenutLevo) image = normalanLevo;
                else image = normalanDesno;
            }
            else if (Tip == NeprijateljTip.Brzi)
            {
                if (okrenutLevo) image = brziLevo;
                else image = brziDesno;
            }
            else 
            {
                if (okrenutLevo) image = tenkLevo;
                else image = tenkDesno;
            }
            g.DrawImage(image, Ivice());
        }
    }
}
