using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atv_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Televisao televisao = new Televisao();
            televisao.LigarTV();
        }
        public class ControleRemoto
        {
            public void LigarTV()
            {
                Console.WriteLine("A TV foi ligada pelo controle!");
            }
        }
        public class Televisao
        {
            public ControleRemoto controleRemoto;

            public Televisao()
            {
                controleRemoto = new ControleRemoto();
            }
            public void LigarTV()
            {
                controleRemoto.LigarTV();
            }
        }
    }
}
