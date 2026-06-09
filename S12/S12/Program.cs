using S12;

class Program
{
    static void Main(string[] args)
    {
        GrafoPND g = new GrafoPND();

        g.AgregarArista("A", "B", 2);
        g.AgregarArista("A", "C", 4);
        g.AgregarArista("B", "D", 4);
        g.AgregarArista("C", "D", 2);
        g.AgregarArista("B", "E", 3);
        g.AgregarArista("D", "E", 3);

        g.Mostrar();

        Console.ReadKey();
    }
}