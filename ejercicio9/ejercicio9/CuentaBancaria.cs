namespace Ejercicio09
{
    class CuentaBancaria
    {
        private int saldo;


        public int Saldo
        {
            get { return saldo; }
        }


        public CuentaBancaria(int inicial)
        {
            saldo = inicial;
        }


        public void Ingreso(int cantidad)
        {
            saldo = saldo + cantidad;
        }


        public bool Reintegro(int cantidad)
        {
            if (saldo >= cantidad)
            {
                saldo = saldo - cantidad;
                return true;
            }


            return false;
        }
    }
}