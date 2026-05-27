namespace espacioCalculadora
{
    public class Calculadora
    {
        private double dato;
        public double resultado => dato;
        public void Sumar(double termino)
        {
            dato += termino;
        }
        public void Resta(double termino)
        {
            dato += termino;
        }
        public void Multiplicar(double termino)
        {
            dato += termino;
        }
        public void Dividir(double termino)
        {
            if (termino == 0)
            {
                Console.WriteLine("No se puede dividir por cero");
            }
            else
            {
                dato /= termino;
            }
        }
        public void limpiar()
        {
            dato = 0;
        }

    }
}