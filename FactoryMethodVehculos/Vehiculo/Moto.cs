using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryMethodVehculos.Vehiculo
{
    public class Moto : IVehiculo
    {
        public void arrancar()
        {
            Console.WriteLine("La moto ha arrancado.");
        }

        public void avanzar()
        {
            Console.WriteLine("La moto está avanzando.");
        }

        public void detenerse()
        {
            Console.WriteLine("La moto se ha detenido.");
        }
    }
}
