using System;
using System.Collections.Generic;
using System.Text;
using FactoryMethodVehculos.Vehiculo;

namespace FactoryMethodVehculos.Factory
{
    internal class CamionFactory : VehiculoFactory
    {
        public override IVehiculo Vehiculo()
        {
            return new Camion();
        }
    }
}
