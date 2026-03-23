using System.Windows.Forms;

namespace MeuSO
{
    public class Kernel
    {
        public void SalvarArquivo(string texto)
        {
            GerenciadorArquivos.Salvar(texto);
        }

        public void ExecutarProcesso()
        {
            GerenciadorProcessos.Executar();
        }

        public void UsarMemoria()
        {
            GerenciadorMemoria.Usar();
        }
    }
}