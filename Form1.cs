using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MeuSO
{
    public partial class Form1 : Form
    {
        Kernel kernel = new Kernel();

        public Form1()
        {
            InitializeComponent();
        }

        private void buttonSalvar_Click(object sender, EventArgs e)
        {
            kernel.SalvarArquivo(textBox1.Text);
            listBox1.Items.Add(textBox1.Text);
            textBox1.Clear();
        }

        private void buttonMostrar_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            var dados = GerenciadorArquivos.Ler();

            foreach (var linha in dados)
            {
                listBox1.Items.Add(linha);
            }
        }

        private void buttonCPU_Click(object sender, EventArgs e)
        {
            kernel.ExecutarProcesso();
        }

        private void buttonRAM_Click(object sender, EventArgs e)
        {
            kernel.UsarMemoria();
        }

        private void buttonExcluir_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                var confirm = MessageBox.Show("Tem certeza que deseja excluir?", "Excluir", MessageBoxButtons.YesNo);

                if (confirm == DialogResult.Yes)
                {
                    listBox1.Items.Remove(listBox1.SelectedItem);
                    File.WriteAllLines("dados.txt", listBox1.Items.Cast<string>());
                }
            }
            else
            {
                MessageBox.Show("Selecione um item para excluir.");
            }
        }
    }
}