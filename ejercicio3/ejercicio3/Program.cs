using System;
using System.Threading;


namespace Ejercicio03
{
    class Sumador
    {
        private readonly int[] datos;
        private readonly int ini, fin;


        public long Resultado { get; private set; }


        public Sumador(int[] datos, int ini, int fin)
        {
            this.datos = datos;
            this.ini = ini;
            this.fin = fin;
        }


        public void Run()
        {
            int posicion = ini;


            while (posicion < fin)
            {
                Resultado += datos[posicion];
                posicion++;
            }
        }
    }


    class Program
    {
        static void Main()
        {
            int[] valores = new int[1000];


            for (int i = 0; i < valores.Length; i++)
            {
                valores[i] = i + 1;
            }


            Sumador[] partes = new Sumador[4];
            Thread[] trabajadores = new Thread[4];


            int tramo = valores.Length / trabajadores.Length;


            for (int i = 0; i < trabajadores.Length; i++)
            {
                partes[i] = new Sumador(valores, i * tramo, (i + 1) * tramo);
                trabajadores[i] = new Thread(partes[i].Run);
                trabajadores[i].Start();
            }


            foreach (Thread hilo in trabajadores)
            {
                hilo.Join();
            }


            long suma = 0;
            int contador = 1;


            foreach (Sumador parte in partes)
            {
                Console.WriteLine($"Tramo {contador}: {parte.Resultado}");
                suma += parte.Resultado;
                contador++;
            }


            Console.WriteLine($"Suma total: {suma}");
        }
    }
}