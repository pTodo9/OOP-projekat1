using System.Drawing.Drawing2D;

namespace OOP_projekat1
{
    public partial class Form1 : Form
    {
        private Igrica igrica;
        private bool gore, dole, levo, desno;
        private bool puca;
        private int mouseX, mouseY;

        private const int svetSirina = 2000;
        private const int svetVisina = 1500;
        public Form1()
        {
            InitializeComponent();
            Cursor = Cursors.Cross;
            igrica = new Igrica(ClientSize.Width, ClientSize.Height, svetSirina, svetVisina);
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            igrica.Crtaj(e.Graphics);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W || e.KeyCode == Keys.Up) gore = true;
            if (e.KeyCode == Keys.S || e.KeyCode == Keys.Down) dole = true;
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left) levo = true;
            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right) desno = true;

            if (e.KeyCode == Keys.R && igrica.krajIgre)
            {
                Restart();
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W || e.KeyCode == Keys.Up) gore = false;
            if (e.KeyCode == Keys.S || e.KeyCode == Keys.Down) dole = false;
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left) levo = false;
            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right) desno = false;
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                puca = true;
            }
            mouseX = e.X;
            mouseY = e.Y;
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                puca = false;
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            mouseX = e.X;
            mouseY = e.Y;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            igrica.Update(gore, dole, levo, desno, puca, mouseX, mouseY);
            Invalidate();
        }
        private void Restart()
        {
            igrica = new Igrica(ClientSize.Width, ClientSize.Height, svetSirina, svetVisina);
            gore = dole = levo = desno = false;
            puca = false;
        }
    }
}
