using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S12
{
    public class GrafoPND
    {
        private List<Vertice> vertices;

        public GrafoPND()
        {
            vertices = new List<Vertice>();
        }

        private Vertice BuscarVertice(string nombre)
        {
            foreach (Vertice v in vertices)
            {
                if (v.Nombre == nombre)
                    return v;
            }

            return null;
        }

        public void AgregarVertice(string nombre)
        {
            if (BuscarVertice(nombre) == null)
            {
                vertices.Add(new Vertice(nombre));
            }
        }

        public void AgregarArista(string origen, string destino, int peso)
        {
            AgregarVertice(origen);
            AgregarVertice(destino);

            BuscarVertice(origen).ListaAdy.Add(
                new Arista(destino, peso));

            BuscarVertice(destino).ListaAdy.Add(
                new Arista(origen, peso));
        }

        public void Mostrar()
        {
            foreach (Vertice v in vertices)
            {
                Console.Write(v.Nombre + " -> ");

                foreach (Arista a in v.ListaAdy)
                {
                    Console.Write("(" + a.Destino +
                                  "," + a.Peso + ") ");
                }

                Console.WriteLine();
            }
        }
    }
}