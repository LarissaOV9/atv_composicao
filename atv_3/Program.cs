using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atv_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carro carro = new Carro();
            carro.Ligar();
        }
        public class Motor
        {
            public void Ligar()
            {
                Console.WriteLine("Motor ligado!");
            }
        }
        public class Carro
        {
            public Motor motor;

            public Carro()
            {
                motor = new Motor();
            }
            public void Ligar()
            {
                motor.Ligar();
            }
        }
    }
}
