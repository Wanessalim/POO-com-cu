using ProjetoBancoForm;
using System;
using System.Windows.Forms;

namespace ProjetoBanco
{
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
           Application.EnableVisualStyles();
           Application.SetCompatibleTextRenderingDefault(false);
           Application.Run(new Fr_CriarConta()); // <-- É AQUI QUE VOCÊ MUDA
        }
    }
}
