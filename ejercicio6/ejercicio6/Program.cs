using System;
using System.Threading;


namespace Ejercicio06
{
    class Cuenta
    {
        private int saldo;
        private readonly object candado = new object();


        public Cuenta(int inicial)
        {
            saldo = inicial;
        }


        public int Saldo
        {
            get { return saldo; }
        }


        public void Modificar(int cantidad, bool protegido)
        {
            if (protegido)
            {
                lock (candado)
                {
                    saldo += cantidad;
                }
            }
            else
            {
                saldo += cantidad;
            }
        }


        public void Ingresar(int cantidad)
        {
            lock (candado)
            {
                saldo += cantidad;
                Console.WriteLine($"Ingresados {cantidad} euros. Saldo: {saldo}");
                Monitor.PulseAll(candado);
            }
        }


        public void Retirar(int cantidad)
        {
            lock (candado)
            {
                while (saldo < cantidad)
                {
                    Console.WriteLine("No hay suficiente dinero");
                    Monitor.Wait(candado);
                }


                saldo -= cantidad;
                Console.WriteLine($"Retirados {cantidad} euros. Saldo: {saldo}");
            }
        }
    }


    class Program
    {
        static void Operaciones(Cuenta cuenta, int cantidad, bool seguro)
        {
            int vueltas = 0;


            while (vueltas < 500000)
            {
                cuenta.Modificar(cantidad, seguro);
                vueltas++;
            }
        }


        static void Comprobar(bool seguro)
        {
            Cuenta cuenta = new Cuenta(10000);


            Thread t1 = new Thread(() => Operaciones(cuenta, 10, seguro));
            Thread t2 = new Thread(() => Operaciones(cuenta, -10, seguro));


            t1.Start();
            t2.Start();


            t1.Join();
            t2.Join();


            Console.WriteLine($"Saldo obtenido: {cuenta.Saldo} - Esperado: 10000");
        }


        static void Main()
        {
            Console.WriteLine("CUENTA SIN PROTECCION");


            for (int i = 0; i < 3; i++)
                Comprobar(false);


            Console.WriteLine("\nCUENTA PROTEGIDA");


            for (int i = 0; i < 3; i++)
                Comprobar(true);


            Console.WriteLine("\nCUENTA CON ESPERA");


            Cuenta banco = new Cuenta(0);


            Thread cliente = new Thread(() => banco.Retirar(50));


            Thread ingresos = new Thread(() =>
            {
                int i = 0;


                while (i < 5)
                {
                    Thread.Sleep(100);
                    banco.Ingresar(10);
                    i++;
                }
            });


            cliente.Start();
            ingresos.Start();


            cliente.Join();
            ingresos.Join();


            Console.WriteLine($"Saldo definitivo: {banco.Saldo}");
        }
    }
}