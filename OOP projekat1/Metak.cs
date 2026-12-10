using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_projekat1
{
    internal class Metak
    {
        public float X;
        public float Y;
        public float SmerX;
        public float SmerY;
        public float Brzina = 10f;
        public int Damage = 1;
        public int Velicina = 6;

        public Metak(float igracX, float igracY, float klikX, float klikY)
        {
            X = igracX;
            Y = igracY;

            float dx = klikX - igracX;
            float dy = klikY - igracY;
            float duzina = (float)Math.Sqrt(dx * dx + dy * dy);

            if (duzina > 0)
            {
                SmerX = dx / duzina;
                SmerY = dy / duzina;
            }

        }

        public Rectangle Ivice()
        {
            return new Rectangle((int)(X - Velicina / 2f), (int)(Y - Velicina / 2f), Velicina, Velicina);
        }

        public void Update()
        {
            X += SmerX * Brzina;
            Y += SmerY * Brzina;
        }

        public bool vanEkrana(int sirinaSveta, int visinaSveta)
        {
            return X < 0 || Y < 0 || X > sirinaSveta || Y > visinaSveta;
        }

        public void Crtaj(Graphics g)
        {
            g.FillEllipse(Brushes.Yellow, Ivice());
        }
    }
}
