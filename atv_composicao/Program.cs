using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atv_composicao
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computador computador = new Computador();
            computador.Iniciar();
        }
        public class Processador
        {
            public void Iniciar()
            {
                Console.WriteLine("Processador iniciado!");
            } 
        }
        public class Computador
        {
            public Processador processador;

            public Computador()
            {
                processador = new Processador();
            }
            public void Iniciar()
            {
                processador.Iniciar();
            }
        }
    }
}
