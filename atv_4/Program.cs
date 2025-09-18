using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atv_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Escola escola = new Escola();
            escola.AbrirSala();
        }
        public class SalaDeAula
        {
            public void AbrirSala()
            {
                Console.WriteLine("Sala de aula aberta!");
            }
        }
        public class Escola
        {
            public SalaDeAula saladeaula;

            public Escola()
            {
                saladeaula = new SalaDeAula();
            }
            public void AbrirSala()
            {
                saladeaula.AbrirSala();
            }
        }
    }
}
