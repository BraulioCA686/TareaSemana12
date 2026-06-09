using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S12
{
    public class Arista
    {
        public string Destino { get; set; }
        public int Peso { get; set; }

        public Arista(string destino, int peso)
        {
            Destino = destino;
            Peso = peso;
        }
    }
}
