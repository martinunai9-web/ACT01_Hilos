using System;
using System.Threading;


namespace Ejercicio02
{
    class Program
    {
        static void EscribirNumeros(object inicio)
        {
            int numero = (int)inicio;


            while (numero <= 10)
            {
                Console.WriteLine($"{Thread.CurrentThread.Name}: {numero}");
                Thread.Sleep(100);
                numero += 2;
            }
        }


        static void Main()
        {
            Thread hilo1 = new Thread(EscribirNumeros);
            Thread hilo2 = new Thread(EscribirNumeros);


            hilo1.Name = "pares";
            hilo2.Name = "impares";


            hilo1.Start(0);
            hilo2.Start(1);


            hilo1.Join();
            hilo2.Join();


            Console.WriteLine("Fin");
        }
    }
}