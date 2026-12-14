using System;
using System.Threading;


namespace Ejercicio09
{
    class Program
    {
        static void SimularBanco()
        {
            Banco banco = new Banco();
            BufferTransacciones cola = new BufferTransacciones();


            Lector lector = new Lector(cola);


            Trabajador trabajador1 = new Trabajador(banco, cola);
            Trabajador trabajador2 = new Trabajador(banco, cola);
            Trabajador trabajador3 = new Trabajador(banco, cola);


            Thread productor = new Thread(lector.Run);


            Thread t1 = new Thread(trabajador1.Run);
            Thread t2 = new Thread(trabajador2.Run);
            Thread t3 = new Thread(trabajador3.Run);


            productor.Start();


            t1.Start();
            t2.Start();
            t3.Start();


            productor.Join();


            t1.Join();
            t2.Join();
            t3.Join();


            banco.MostrarResultados();
        }


        static void Main()
        {
            int prueba = 1;


            while (prueba <= 5)
            {
                Console.WriteLine($"\nPRUEBA NUMERO {prueba}");


                SimularBanco();


                prueba++;
            }


            Console.WriteLine("\nFin de las operaciones");
        }
    }
}