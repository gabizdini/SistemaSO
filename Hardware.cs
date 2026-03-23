using System.Windows.Forms;

namespace MeuSO
{
    public class Hardware
    {
        public static void UsarCPU()
        {
            MessageBox.Show("CPU executando processo");
        }

        public static void UsarRAM()
        {
            MessageBox.Show("RAM sendo utilizada");
        }

        public static void UsarHD()
        {
            MessageBox.Show("HD acessado");
        }
    }
}