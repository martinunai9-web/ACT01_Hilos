using System.Threading;


namespace Ejercicio09
{
    class BufferTransacciones
    {
        private Transaccion[] cola = new Transaccion[10];
        private int primero, ultimo, cantidad;


        private readonly object candado = new object();


        public void Almacenar(Transaccion movimiento)
        {
            lock (candado)
            {
                while (cantidad == cola.Length)
                {
                    Monitor.Wait(candado);
                }


                cola[ultimo] = movimiento;
                ultimo++;


                if (ultimo == cola.Length)
                {
                    ultimo = 0;
                }


                cantidad++;
                Monitor.PulseAll(candado);
            }
        }


        public Transaccion Extraer()
        {
            lock (candado)
            {
                while (cantidad == 0)
                {
                    Monitor.Wait(candado);
                }


                Transaccion movimiento = cola[primero];
                primero++;


                if (primero == cola.Length)
                {
                    primero = 0;
                }


                cantidad--;
                Monitor.PulseAll(candado);


                return movimiento;
            }
        }
    }
}