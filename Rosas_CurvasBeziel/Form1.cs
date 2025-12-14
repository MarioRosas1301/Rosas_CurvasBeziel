using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Rosas_CurvasBeziel
{
    public partial class Form1 : Form
    {
        private List<PointF> puntos = new List<PointF>();
        private Bitmap lienzo;
        private Timer timer;
        private float t = 0f;
        private const float dt = 0.005f;
        private int puntosNecesarios = 3;
        private bool animar = false;

        public Form1()
        {
            InitializeComponent();  

            timer = new Timer();
            timer.Interval = 15;
            timer.Tick += Timer_Tick;

            panelDibujo.GetType().GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(panelDibujo, true, null);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lienzo = new Bitmap(panelDibujo.Width, panelDibujo.Height);
            using (Graphics g = Graphics.FromImage(lienzo))
                g.Clear(Color.White);
        }

        private void panelDibujo_MouseClick(object sender, MouseEventArgs e)
        {
            if (timer.Enabled) return;

            if (puntos.Count == puntosNecesarios)
            {
                puntos.Clear();
                Limpiar();
            }

            puntos.Add(e.Location);
            panelDibujo.Invalidate();
            ActualizarEstado();
        }

        private void panelDibujo_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (lienzo != null)
                g.DrawImageUnscaled(lienzo, 0, 0);

            if (puntos.Count >= 2)
                g.DrawLines(Pens.Gray, puntos.ToArray());

            DibujarPuntos(g);

            if (animar && puntos.Count == puntosNecesarios)
            {
                PointF p = BezierGeneral(t);
                g.FillEllipse(Brushes.Red, p.X - 5, p.Y - 5, 10, 10);
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (t > 1)
            {
                timer.Stop();
                animar = false;
                return;
            }

            PointF p = BezierGeneral(t);

            using (Graphics g = Graphics.FromImage(lienzo))
                g.FillEllipse(Brushes.Blue, p.X - 2, p.Y - 2, 4, 4);

            t += dt;
            panelDibujo.Invalidate();
        }

        private PointF BezierGeneral(float t)
        {
            List<PointF> temp = new List<PointF>(puntos);

            while (temp.Count > 1)
            {
                List<PointF> nuevo = new List<PointF>();
                for (int i = 0; i < temp.Count - 1; i++)
                {
                    float x = (1 - t) * temp[i].X + t * temp[i + 1].X;
                    float y = (1 - t) * temp[i].Y + t * temp[i + 1].Y;
                    nuevo.Add(new PointF(x, y));
                }
                temp = nuevo;
            }
            return temp[0];
        }

        private void DibujarPuntos(Graphics g)
        {
            for (int i = 0; i < puntos.Count; i++)
            {
                g.FillEllipse(Brushes.Red, puntos[i].X - 4, puntos[i].Y - 4, 8, 8);
                g.DrawString($"P{i}", Font, Brushes.Black,
                    puntos[i].X + 6, puntos[i].Y - 6);
            }
        }

        private void Limpiar()
        {
            using (Graphics g = Graphics.FromImage(lienzo))
                g.Clear(Color.White);
        }

        private void ActualizarEstado()
        {
            lblEstado.Text = $"Puntos: {puntos.Count}/{puntosNecesarios}";
        }

        private void btnCurva_Click(object sender, EventArgs e)
        {
            if (puntos.Count != puntosNecesarios) return;
            Limpiar();
            t = 0;
            animar = false;
            timer.Start();
        }

        private void btnAnimacion_Click(object sender, EventArgs e)
        {
            if (puntos.Count != puntosNecesarios) return;
            Limpiar();
            t = 0;
            animar = true;
            timer.Start();
        }

        private void btnGrado1_Click(object sender, EventArgs e)
        {
            puntosNecesarios = 2;
            Resetear();
        }

        private void btnGrado2_Click(object sender, EventArgs e)
        {
            puntosNecesarios = 3;
            Resetear();
        }

        private void btnGrado3_Click(object sender, EventArgs e)
        {
            puntosNecesarios = 4;
            Resetear();
        }

        private void btnSuperior_Click(object sender, EventArgs e)
        {
            puntosNecesarios = (int)numPuntos.Value;
            Resetear();
        }

        private void btnRastro_Click(object sender, EventArgs e)
        {
            if (puntos.Count != puntosNecesarios) return;
            Limpiar();
            t = 0;
            animar = true;
            timer.Start();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Resetear();
        }

        private void btnGradoSuperior_Click(object sender, EventArgs e)
        {
            puntosNecesarios = (int)numPuntos.Value;
            Resetear();
        }


        private void Resetear()
        {
            puntos.Clear();
            Limpiar();
            t = 0;
            timer.Stop();
            panelDibujo.Invalidate();
            ActualizarEstado();
        }
    }
}
