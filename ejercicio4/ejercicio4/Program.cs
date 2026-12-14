using System;
using System.Threading;


namespace Ejercicio04
{
    class Program
    {
        static void Esperar()
        {
            Thread.Sleep(500);
        }


        static void Main()
        {
            Thread hilo = new Thread(Esperar);


            Console.WriteLine($"Estado inicial: {hilo.ThreadState}");


            hilo.Start();


            Console.WriteLine($"Estado al iniciar: {hilo.ThreadState}");


            Thread.Sleep(100);


            Console.WriteLine($"Estado durante la espera: {hilo.ThreadState}");


            hilo.Join();


            Console.WriteLine($"Estado final: {hilo.ThreadState}");
            Console.WriteLine($"Hilo vivo: {hilo.IsAlive}");
        }
    }
}