namespace Ejercicio09
{
    class Transaccion
    {
        public int Origen { get; private set; }
        public int Destino { get; private set; }
        public int Cantidad { get; private set; }


        public Transaccion(int origen, int destino, int cantidad)
        {
            this.Origen = origen;
            this.Destino = destino;
            this.Cantidad = cantidad;
        }
    }
}