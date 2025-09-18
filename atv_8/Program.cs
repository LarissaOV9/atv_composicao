using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atv_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cozinha cozinha = new Cozinha();
            cozinha.PrepararComida();
        }
        public class Cozinha
        {
            public void PrepararComida()
            {
                Console.WriteLine("Comida sendo preparada!");
            }
        }
        public class Restaurante
        {
            public Cozinha cozinha;

            public Restaurante()
            {
                Cozinha cozinha = new Cozinha();
            }
            public void PrepararComida()
            {
                cozinha.PrepararComida();
            }
        }
    }
}
