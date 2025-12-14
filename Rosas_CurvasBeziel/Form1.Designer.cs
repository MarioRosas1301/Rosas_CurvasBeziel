using System.Drawing;
using System.Windows.Forms;

namespace Rosas_CurvasBeziel
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelDibujo;
        private System.Windows.Forms.Button btnCurva;
        private System.Windows.Forms.Button btnAnimacion;
        private System.Windows.Forms.Button btnRastro;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnGrado1;
        private System.Windows.Forms.Button btnGrado2;
        private System.Windows.Forms.Button btnGrado3;
        private System.Windows.Forms.Button btnGradoSuperior;
        private System.Windows.Forms.Label lblInstrucciones;
        private System.Windows.Forms.Label lblGrado;
        private System.Windows.Forms.Label lblPuntos;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.NumericUpDown numPuntos;
        private System.Windows.Forms.Button btnSuperior;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelDibujo = new System.Windows.Forms.Panel();
            btnCurva = new System.Windows.Forms.Button();
            btnAnimacion = new System.Windows.Forms.Button();
            btnRastro = new System.Windows.Forms.Button();
            btnLimpiar = new System.Windows.Forms.Button();
            btnGrado1 = new System.Windows.Forms.Button();
            btnGrado2 = new System.Windows.Forms.Button();
            btnGrado3 = new System.Windows.Forms.Button();
            btnGradoSuperior = new System.Windows.Forms.Button();
            lblInstrucciones = new System.Windows.Forms.Label();
            lblGrado = new System.Windows.Forms.Label();
            lblPuntos = new System.Windows.Forms.Label();
            lblEstado = new System.Windows.Forms.Label();

            panelDibujo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panelDibujo.Location = new System.Drawing.Point(12, 12);
            panelDibujo.Size = new System.Drawing.Size(760, 360);
            panelDibujo.Paint += panelDibujo_Paint;
            panelDibujo.MouseClick += panelDibujo_MouseClick;

            btnCurva.Text = "Curva";
            btnCurva.Location = new System.Drawing.Point(12, 390);
            btnCurva.Click += btnCurva_Click;

            btnAnimacion.Text = "Animación";
            btnAnimacion.Location = new System.Drawing.Point(90, 390);
            btnAnimacion.Click += btnAnimacion_Click;

            btnRastro.Text = "Rastro";
            btnRastro.Location = new System.Drawing.Point(190, 390);
            btnRastro.Click += btnRastro_Click;

            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Location = new System.Drawing.Point(290, 390);
            btnLimpiar.Click += btnLimpiar_Click;

            btnGrado1.Text = "Grado 1";
            btnGrado1.Location = new System.Drawing.Point(390, 390);
            btnGrado1.Click += btnGrado1_Click;

            btnGrado2.Text = "Grado 2";
            btnGrado2.Location = new System.Drawing.Point(480, 390);
            btnGrado2.Click += btnGrado2_Click;

            btnGrado3.Text = "Grado 3";
            btnGrado3.Location = new System.Drawing.Point(570, 390);
            btnGrado3.Click += btnGrado3_Click;

            btnGradoSuperior.Text = "Grado Superior";
            btnGradoSuperior.Location = new System.Drawing.Point(660, 390);
            btnGradoSuperior.Click += btnGradoSuperior_Click;

            lblInstrucciones.Location = new System.Drawing.Point(12, 425);
            lblGrado.Location = new System.Drawing.Point(300, 425);
            lblPuntos.Location = new System.Drawing.Point(420, 425);
            lblEstado.Location = new System.Drawing.Point(550, 425);

            numPuntos = new NumericUpDown();
            numPuntos.Minimum = 2;
            numPuntos.Maximum = 20;
            numPuntos.Value = 5;
            numPuntos.Location = new Point(650, 390);

            btnSuperior = new Button();
            btnSuperior.Text = "Grado Superior";
            btnSuperior.Location = new Point(650, 420);
            btnSuperior.Click += btnSuperior_Click;

            Controls.Add(numPuntos);
            Controls.Add(btnSuperior);


            Controls.AddRange(new System.Windows.Forms.Control[]
            {
                panelDibujo, btnCurva, btnAnimacion, btnRastro, btnLimpiar,
                btnGrado1, btnGrado2, btnGrado3, btnGradoSuperior,
                lblInstrucciones, lblGrado, lblPuntos, lblEstado
            });

            Text = "Curvas Bézier";
            ClientSize = new System.Drawing.Size(800, 460);
            Load += Form1_Load;
        }
    }
}
