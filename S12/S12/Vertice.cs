using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S12
{
    public class Vertice
    {
        public string Nombre { get; set; }
        public List<Arista> ListaAdy { get; set; }

        public Vertice(string nombre)
        {
            Nombre = nombre;
            ListaAdy = new List<Arista>();
        }
    }
}
