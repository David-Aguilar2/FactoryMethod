using System;
using System.Collections.Generic;
using System.Text;
using FactoryMethodVehculos.Vehiculo;

namespace FactoryMethodVehculos.Factory
{
    internal class CarroFactory : VehiculoFactory
    {
        public override IVehiculo Vehiculo()
        {
            return new Carro();
        }
    }
}
