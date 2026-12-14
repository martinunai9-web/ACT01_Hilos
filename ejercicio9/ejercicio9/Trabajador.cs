namespace Ejercicio09
{
    class Trabajador
    {
        private Banco banco;
        private BufferTransacciones cola;


        public Trabajador(Banco banco, BufferTransacciones cola)
        {
            this.banco = banco;
            this.cola = cola;
        }


        public void Run()
        {
            Transaccion movimiento = cola.Extraer();


            while (movimiento != null)
            {
                banco.Transferir(movimiento);
                movimiento = cola.Extraer();
            }
        }
    }
}