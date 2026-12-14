using System;


namespace Ejercicio09
{
    class Lector
    {
        private BufferTransacciones cola;


        public Lector(BufferTransacciones cola)
        {
            this.cola = cola;
        }


        public void Run()
        {
            Random azar = new Random();
            int generadas = 0;


            while (generadas < 200)
            {
                int origen = azar.Next(5);
                int destino;


                do
                {
                    destino = azar.Next(5);
                }
                while (destino == origen);


                int dinero = azar.Next(1, 601);


                cola.Almacenar(new Transaccion(origen, destino, dinero));


                generadas++;
            }


            cola.Almacenar(null);
            cola.Almacenar(null);
            cola.Almacenar(null);
        }
    }
}