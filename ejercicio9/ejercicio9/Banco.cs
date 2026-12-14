using System;


namespace Ejercicio09
{
    class Banco
    {
        private CuentaBancaria[] cuentas = new CuentaBancaria[5];
        private readonly object candado = new object();


        private int correctas;
        private int fallidas;


        public Banco()
        {
            int i = 0;


            while (i < cuentas.Length)
            {
                cuentas[i] = new CuentaBancaria(1000);
                i++;
            }
        }


        public void Transferir(Transaccion movimiento)
        {
            lock (candado)
            {
                CuentaBancaria origen = cuentas[movimiento.Origen];
                CuentaBancaria destino = cuentas[movimiento.Destino];


                if (!origen.Reintegro(movimiento.Cantidad))
                {
                    fallidas++;
                    return;
                }


                destino.Ingreso(movimiento.Cantidad);
                correctas++;
            }
        }


        public void MostrarResultados()
        {
            int suma = 0;
            int numero = 1;


            foreach (CuentaBancaria cuenta in cuentas)
            {
                Console.WriteLine($"Cuenta {numero}: {cuenta.Saldo} euros");
                suma += cuenta.Saldo;
                numero++;
            }


            Console.WriteLine($"Dinero total: {suma}");
            Console.WriteLine($"Transferencias realizadas: {correctas}");
            Console.WriteLine($"Transferencias rechazadas: {fallidas}");
            Console.WriteLine($"Operaciones totales: {correctas + fallidas}");
        }
    }
}