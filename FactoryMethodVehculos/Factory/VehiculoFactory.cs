using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryMethodVehculos.Factory
{
    public abstract class VehiculoFactory
    {
        public abstract IVehiculo Vehiculo();

        public IVehiculo selecionar()
        {
            IVehiculo vehiculo = Vehiculo();
            vehiculo.arrancar();
            vehiculo.avanzar();
            vehiculo.detenerse();
            return vehiculo;
        }
    }
}
