using System;
using System.Threading;


namespace Ejercicio08
{
    class Hilo
    {
        private string nombre;


        public Hilo(string nombre)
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


    class Sumador
    {
        private int[] numeros;
        public long Resultado;


        public Sumador(int[] numeros)
        {
            this.numeros = numeros;
        }


        public void Run()
        {
            foreach (int numero in numeros)
            {
                Resultado += numero;
            }
        }
    }


    class CuentaC
    {
        private int saldo;
        private readonly object candado = new object();


        public void Ingresar(int cantidad)
        {
            lock (candado)
            {
                saldo += cantidad;
                Monitor.PulseAll(candado);
            }
        }


        public void Retirar(int cantidad)
        {
            lock (candado)
            {
                while (saldo < cantidad)
                {
                    Monitor.Wait(candado);
                }


                saldo -= cantidad;


                Console.WriteLine($"Retirada realizada. Saldo: {saldo}");
            }
        }
    }


    class AvisoD
    {
        private bool listo;
        private readonly object candado = new object();


        public void Avisar()
        {
            lock (candado)
            {
                listo = true;
                Monitor.PulseAll(candado);
            }
        }


        public void Esperar()
        {
            lock (candado)
            {
                while (!listo)
                {
                    Monitor.Wait(candado);
                }


                Console.WriteLine("El hilo ha recibido el aviso");
            }
        }
    }


    class ContadorE
    {
        public int Valor;
        private readonly object candado = new object();


        public void Incrementar()
        {
            lock (candado)
            {
                Valor++;
            }
        }
    }


    class Program
    {
        static void ApartadoA()
        {
            Hilo primero = new Hilo("Jamaica");
            Hilo segundo = new Hilo("Fiji");


            Thread a = new Thread(primero.Run);
            Thread b = new Thread(segundo.Run);


            a.Start();
            b.Start();


            a.Join();
            b.Join();


            Console.WriteLine("Hilos finalizados");
        }


        static void ApartadoB()
        {
            int[] valores = new int[5000000];


            for (int i = 0; i < valores.Length; i++)
            {
                valores[i] = 1;
            }


            Sumador suma = new Sumador(valores);


            Thread trabajador = new Thread(suma.Run);


            trabajador.Start();
            trabajador.Join();


            Console.WriteLine($"Resultado de la suma: {suma.Resultado}");
        }


        static void ApartadoC()
        {
            CuentaC banco = new CuentaC();


            Thread a = new Thread(() => banco.Retirar(50));
            Thread b = new Thread(() => banco.Retirar(50));


            a.Start();
            b.Start();


            for (int i = 0; i < 2; i++)
            {
                banco.Ingresar(50);
                Thread.Sleep(100);
            }


            a.Join();
            b.Join();
        }


        static void ApartadoD()
        {
            AvisoD mensaje = new AvisoD();


            Thread hilo = new Thread(mensaje.Esperar);


            hilo.Start();
            mensaje.Avisar();
            hilo.Join();
        }


        static void ApartadoE()
        {
            ContadorE c = new ContadorE();


            Thread[] trabajadores = new Thread[4];


            for (int i = 0; i < trabajadores.Length; i++)
            {
                trabajadores[i] = new Thread(() =>
                {
                    int vueltas = 0;


                    while (vueltas < 100000)
                    {
                        c.Incrementar();
                        vueltas++;
                    }
                });


                trabajadores[i].Start();
            }


            foreach (Thread hilo in trabajadores)
            {
                hilo.Join();
            }


            Console.WriteLine($"Resultado: {c.Valor} de 400000");
        }


        static void Main()
        {
            Console.WriteLine("APARTADO A");
            ApartadoA();


            Console.WriteLine("\nAPARTADO B");
            ApartadoB();


            Console.WriteLine("\nAPARTADO C");
            ApartadoC();


            Console.WriteLine("\nAPARTADO D");
            ApartadoD();


            Console.WriteLine("\nAPARTADO E");
            ApartadoE();


            Console.WriteLine("\nPrograma finalizado correctamente");
        }
    }
}