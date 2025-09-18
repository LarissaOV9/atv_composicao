using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atv_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Livro livro = new Livro();
            livro.Ler();
        }
        public class Pagina
        {
            public void Ler()
            {
                Console.WriteLine("Página sendo lida!");
            }
        }
        public class Livro
        {
            public Pagina pagina;

            public Livro()
            {
                pagina = new Pagina();
            }
            public void Ler()
            {
                pagina.Ler();
            }
        }
    }
}
