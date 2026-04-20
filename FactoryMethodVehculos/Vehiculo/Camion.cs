using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryMethodVehculos.Vehiculo
{
    public class Camion : IVehiculo
    {
        public void arrancar()
        {
            Console.WriteLine("El camión ha arrancado.");
        }

        public void avanzar()
        {
            Console.WriteLine("El camión está avanzando.");
        }

        public void detenerse()
        {
            Console.WriteLine("El camión se ha detenido.");
        }
    }
}
