using System;
using System.Threading;


namespace Ejercicio05
{
    class Contador
    {
        public int Valor;
        private readonly object candado = new object();


        public void Sumar()
        {
            Valor++;
        }


        public void SumarSeguro()
        {
            lock (candado)
            {
                Valor++;
            }
        }


        public void SumarAtomico()
        {
            Interlocked.Increment(ref Valor);
        }
    }


    class Program
    {
        static void Trabajar(Action accion)
        {
            Thread[] trabajadores = new Thread[4];


            for (int i = 0; i < trabajadores.Length; i++)
            {
                trabajadores[i] = new Thread(() =>
                {
                    int vueltas = 0;


                    while (vueltas < 100000)
                    {
                        accion();
                        vueltas++;
                    }
                });


                trabajadores[i].Start();
            }


            foreach (Thread trabajador in trabajadores)
            {
                trabajador.Join();
            }
        }


        static void Main()
        {
            Console.WriteLine("SIN PROTECCION");


            for (int i = 0; i < 5; i++)
            {
                Contador c = new Contador();
                Trabajar(c.Sumar);
                Console.WriteLine($"Esperado: 400000 Obtenido: {c.Valor}");
            }


            Console.WriteLine("\nCON LOCK");


            for (int i = 0; i < 5; i++)
            {
                Contador c = new Contador();
                Trabajar(c.SumarSeguro);
                Console.WriteLine($"Esperado: 400000 Obtenido: {c.Valor}");
            }


            Console.WriteLine("\nCON INTERLOCKED");


            for (int i = 0; i < 5; i++)
            {
                Contador c = new Contador();
                Trabajar(c.SumarAtomico);
                Console.WriteLine($"Esperado: 400000 Obtenido: {c.Valor}");
            }
        }
    }
}