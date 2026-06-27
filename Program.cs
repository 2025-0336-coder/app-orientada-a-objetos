
using System;

namespace SistemaVehiculos
{
    
    public abstract class Vehiculo
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }

        public Vehiculo(string marca, string modelo)
        {
            Marca = marca;
            Modelo = modelo;
        }

        public abstract void MostrarInformacion();
    }

    
    public class Carro : Vehiculo
    {
        public int Puertas { get; set; }

        public Carro(string marca, string modelo, int puertas)
            : base(marca, modelo)
        {
            Puertas = puertas;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("----- CARRO -----");
            Console.WriteLine("marca: " + Marca);
            Console.WriteLine("modelo: " + Modelo);
            Console.WriteLine("puertas: " + Puertas);
        }
    }

   
    public class Motocicleta : Vehiculo
    {
        public bool TieneCasco { get; set; }

        public Motocicleta(string marca, string modelo, bool tieneCasco)
            : base(marca, modelo)
        {
            TieneCasco = tieneCasco;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("----- MOTOCICLETA -----");
            Console.WriteLine("Mmarca: " + Marca);
            Console.WriteLine("modelo: " + Modelo);

            if (TieneCasco)
                Console.WriteLine("incluye casco");
            else
                Console.WriteLine("no incluye casco");
        }
    }

    
    public class Conductor
    {
        private string nombre;
        private int edad;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public int Edad
        {
            get { return edad; }
            set
            {
                if (value >= 18)
                    edad = value;
                else
                    edad = 18;
            }
        }

        public void MostrarConductor()
        {
            Console.WriteLine("nombre: " + Nombre);
            Console.WriteLine("edad: " + Edad);
        }
    }

   
    public class Garaje
    {
        public string Nombre { get; set; }

        public Garaje(string nombre)
        {
            Nombre = nombre;
        }

        public void MostrarGaraje()
        {
            Console.WriteLine("garaje: " + Nombre);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Garaje garaje = new Garaje("garaje central");

            Conductor conductor = new Conductor();
            conductor.Nombre = "juan perez";
            conductor.Edad = 25;

            Carro carro = new Carro("toyota", "jorolla", 4);

            Motocicleta moto = new Motocicleta("Honda", "CBR", true);

            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("===== SISTEMA DE VEHÍCULOS =====");
                Console.WriteLine("1. mostrar garaje");
                Console.WriteLine("2. mostrar conductor");
                Console.WriteLine("3. mostrar carro");
                Console.WriteLine("4. mostrar motocicleta");
                Console.WriteLine("5. mostrar todo");
                Console.WriteLine("0. salir");
                Console.Write("seleccione una opcion: ");

                opcion = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        garaje.MostrarGaraje();
                        break;

                    case 2:
                        conductor.MostrarConductor();
                        break;

                    case 3:
                        carro.MostrarInformacion();
                        break;

                    case 4:
                        moto.MostrarInformacion();
                        break;

                    case 5:
                        garaje.MostrarGaraje();
                        Console.WriteLine();

                        conductor.MostrarConductor();
                        Console.WriteLine();

                        carro.MostrarInformacion();
                        Console.WriteLine();

                        moto.MostrarInformacion();
                        break;

                    case 0:
                        Console.WriteLine("programa finalizado");
                        break;

                    default:
                        Console.WriteLine("opcion invalida.");
                        break;
                }

                if (opcion != 0)
                {
                    Console.WriteLine();
                    Console.WriteLine("presione una tecla para continuar.");
                    Console.ReadKey();
                }

            } while (opcion != 0);
        }
    }
}