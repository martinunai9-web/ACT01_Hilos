using System;
using System.Threading;


namespace Ejercicio01
{
    class Saludo
    {
        private readonly string nombre;


        public Saludo(string nombre)
        {
            this.nombre = nombre;
        }


        public void Run()
        {
            int numero = 1;


            while (numero <= 3)
            {
                Console.WriteLine($"{nombre}: {numero}");
                Thread.Sleep(100);
                numero++;
            }
        }
    }


    class Program
    {
        static void Main()
        {
            Saludo primero = new Saludo("Izan");
            Saludo segundo = new Saludo("Unai");


            Thread t1 = new Thread(primero.Run);
            Thread t2 = new Thread(segundo.Run);


            t1.Start();
            t2.Start();


            t1.Join();
            t2.Join();


            Console.WriteLine("Fin de Main");
        }
    }
}