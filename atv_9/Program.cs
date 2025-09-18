using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atv_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Aviao aviao = new Aviao();
            aviao.Ativar();
        }
        public class PilotoAutomatico
        {
            public void Ativar()
            {
                Console.WriteLine("Piloto automático ativado!");
            }
        }
        public class Aviao
        {
            public PilotoAutomatico pilotoautomatico;

            public Aviao()
            {
                pilotoautomatico = new PilotoAutomatico();
            }
            public void Ativar()
            {
                pilotoautomatico.Ativar();
            }
        }
    }
}
