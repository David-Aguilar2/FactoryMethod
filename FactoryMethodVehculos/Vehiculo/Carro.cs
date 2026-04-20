using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryMethodVehculos.Vehiculo
{
    public class Carro : IVehiculo
    {
        public void arrancar()
        {
            Console.WriteLine("El carro ha arrancado.");
        }

        public void avanzar()
        {
            Console.WriteLine("El carro está avanzando.");
        }

        public void detenerse()
        {
            Console.WriteLine("El carro se ha detenido.");
        }
    }
}
