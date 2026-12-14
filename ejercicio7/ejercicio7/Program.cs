using System;
using System.Threading;


namespace Ejercicio07
{
    class Cola
    {
        private readonly int[] datos;
        private int entrada, salida, ocupados;
        private readonly object candado = new object();


        public Cola(int capacidad)
        {
            datos = new int[capacidad];
        }


        public void Almacenar(int numero)
        {
            lock (candado)
            {
                while (ocupados == datos.Length)
                {
                    Monitor.Wait(candado);
                }


                datos[entrada] = numero;
                entrada = (entrada + 1) % datos.Length;
                ocupados++;


                Monitor.PulseAll(candado);
            }
        }


        public int Extraer()
        {
            lock (candado)
            {
                while (ocupados == 0)
                {
                    Monitor.Wait(candado);
                }


                int numero = datos[salida];
                salida = (salida + 1) % datos.Length;
                ocupados--;


                Monitor.PulseAll(candado);


                return numero;
            }
        }
    }


    class Program
    {
        static long Consumir(Cola cola)
        {
            long resultado = 0;
            int contador = 0;


            while (contador < 10)
            {
                resultado += cola.Extraer();
                contador++;
            }


            return resultado;
        }


        static void Comprobar(int capacidad)
        {
            Cola cola = new Cola(capacidad);


            long suma1 = 0;
            long suma2 = 0;


            Thread productor = new Thread(() =>
            {
                int numero = 0;


                while (numero < 20)
                {
                    cola.Almacenar(numero);
                    numero++;
                }
            });


            Thread consumidor1 = new Thread(() =>
            {
                suma1 = Consumir(cola);
            });


            Thread consumidor2 = new Thread(() =>
            {
                suma2 = Consumir(cola);
            });


            productor.Start();
            consumidor1.Start();
            consumidor2.Start();


            productor.Join();
            consumidor1.Join();
            consumidor2.Join();


            Console.WriteLine($"Primer consumidor: {suma1}");
            Console.WriteLine($"Segundo consumidor: {suma2}");
            Console.WriteLine($"Suma total: {suma1 + suma2}");
        }


        static void Main()
        {
            Console.WriteLine("CAPACIDAD DE 3");


            int prueba = 1;


            while (prueba <= 5)
            {
                Console.WriteLine($"\nPrueba {prueba}");
                Comprobar(3);
                prueba++;
            }


            Console.WriteLine("\nCAPACIDAD DE 1");
            Comprobar(1);
        }
    }
}