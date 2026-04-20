using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryMethodVehculos
{
    public interface IVehiculo
    {
        public void arrancar();
        public void avanzar();
        public void detenerse();
    }
}
