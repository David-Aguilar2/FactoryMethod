using FactoryMethodVehculos.Factory;

namespace FactoryMethodVehculos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Selecciona el tipo de vehículo que deseas crear:");
            Console.WriteLine("1. Carro\n2.Camión\n3.Moto\n");

            int opcion = Convert.ToInt32(Console.ReadLine());

            VehiculoFactory factory;
            switch (opcion)
            {
                case 1:
                    factory = new CarroFactory();
                    break;
                case 2:
                    factory = new CamionFactory();
                    break;
                case 3:
                    factory = new MotoFactory();
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    return;
            }
            var vehiculo = factory.Vehiculo();
            vehiculo.arrancar();
            vehiculo.avanzar();
            vehiculo.detenerse();
        }
    }
}