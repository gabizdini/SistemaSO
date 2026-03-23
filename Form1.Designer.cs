using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MeuSO
{
    partial class Form1
    {
        private IContainer components = null;

        private TextBox textBox1;
        private Button buttonSalvar;
        private Button buttonMostrar;
        private Button buttonCPU;
        private Button buttonRAM;
        private Button buttonExcluir;
        private ListBox listBox1;
        private Label labelTitulo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new Container();

            this.textBox1 = new TextBox();
            this.buttonSalvar = new Button();
            this.buttonMostrar = new Button();
            this.buttonCPU = new Button();
            this.buttonRAM = new Button();
            this.buttonExcluir = new Button();
            this.listBox1 = new ListBox();
            this.labelTitulo = new Label();

            // FORM
            this.ClientSize = new Size(700, 450);
            this.BackColor = Color.FromArgb(25, 25, 25);
            this.Text = "Mini Sistema Operacional";

            // TÍTULO
            this.labelTitulo.Text = "Sistema Operacional";
            this.labelTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            this.labelTitulo.ForeColor = Color.White;
            this.labelTitulo.Location = new Point(20, 20);
            this.labelTitulo.AutoSize = true;

            // TEXTBOX
            this.textBox1.Location = new Point(20, 80);
            this.textBox1.Size = new Size(400, 30);
            this.textBox1.Font = new Font("Segoe UI", 11);
            this.textBox1.BackColor = Color.FromArgb(40, 40, 40);
            this.textBox1.ForeColor = Color.White;

            // SALVAR
            this.buttonSalvar.Text = "Salvar";
            this.buttonSalvar.Location = new Point(440, 80);
            this.buttonSalvar.Size = new Size(120, 35);
            this.buttonSalvar.BackColor = Color.FromArgb(0, 120, 215);
            this.buttonSalvar.ForeColor = Color.White;
            this.buttonSalvar.FlatStyle = FlatStyle.Flat;
            this.buttonSalvar.Click += new EventHandler(this.buttonSalvar_Click);

            // MOSTRAR
            this.buttonMostrar.Text = "Carregar";
            this.buttonMostrar.Location = new Point(570, 80);
            this.buttonMostrar.Size = new Size(120, 35);
            this.buttonMostrar.BackColor = Color.FromArgb(0, 153, 188);
            this.buttonMostrar.ForeColor = Color.White;
            this.buttonMostrar.FlatStyle = FlatStyle.Flat;
            this.buttonMostrar.Click += new EventHandler(this.buttonMostrar_Click);

            // LISTBOX
            this.listBox1.Location = new Point(20, 130);
            this.listBox1.Size = new Size(400, 250);
            this.listBox1.Font = new Font("Segoe UI", 11);
            this.listBox1.BackColor = Color.FromArgb(40, 40, 40);
            this.listBox1.ForeColor = Color.White;

            // CPU
            this.buttonCPU.Text = "CPU";
            this.buttonCPU.Location = new Point(440, 150);
            this.buttonCPU.Size = new Size(120, 40);
            this.buttonCPU.BackColor = Color.FromArgb(255, 140, 0);
            this.buttonCPU.ForeColor = Color.White;
            this.buttonCPU.FlatStyle = FlatStyle.Flat;
            this.buttonCPU.Click += new EventHandler(this.buttonCPU_Click);

            // RAM
            this.buttonRAM.Text = "RAM";
            this.buttonRAM.Location = new Point(570, 150);
            this.buttonRAM.Size = new Size(120, 40);
            this.buttonRAM.BackColor = Color.FromArgb(46, 204, 113);
            this.buttonRAM.ForeColor = Color.White;
            this.buttonRAM.FlatStyle = FlatStyle.Flat;
            this.buttonRAM.Click += new EventHandler(this.buttonRAM_Click);

            // EXCLUIR
            this.buttonExcluir.Text = "Excluir";
            this.buttonExcluir.Location = new Point(440, 220);
            this.buttonExcluir.Size = new Size(250, 40);
            this.buttonExcluir.BackColor = Color.FromArgb(200, 50, 50);
            this.buttonExcluir.ForeColor = Color.White;
            this.buttonExcluir.FlatStyle = FlatStyle.Flat;
            this.buttonExcluir.Click += new EventHandler(this.buttonExcluir_Click);

            // ADD
            this.Controls.Add(this.labelTitulo);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.buttonSalvar);
            this.Controls.Add(this.buttonMostrar);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.buttonCPU);
            this.Controls.Add(this.buttonRAM);
            this.Controls.Add(this.buttonExcluir);
        }
    }
}