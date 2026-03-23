using System.IO;

namespace MeuSO
{
    public class GerenciadorArquivos
    {
        public static void Salvar(string texto)
        {
            File.AppendAllText("dados.txt", texto + System.Environment.NewLine);
        }

        public static string[] Ler()
        {
            if (File.Exists("dados.txt"))
                return File.ReadAllLines("dados.txt");

            return new string[0];
        }
    }
}