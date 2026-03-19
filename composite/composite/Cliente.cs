using System;

namespace CompositeComputadora
{
    public class Cliente
    {
        public void Ejecutar()
        {
            Componente pc = new Paquete("Mi PC");
            int opcion;

            do
            {
                Console.WriteLine("\n--- ARMA TU COMPUTADORA ---");
                Console.WriteLine("1. Procesador");
                Console.WriteLine("2. RAM");
                Console.WriteLine("3. Almacenamiento");
                Console.WriteLine("4. Tarjeta gráfica");
                Console.WriteLine("5. Ver configuración");
                Console.WriteLine("6. Ver total");
                Console.WriteLine("0. Salir");

                Console.Write("Elige opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        AgregarCPU(pc);
                        break;

                    case 2:
                        AgregarRAM(pc);
                        break;

                    case 3:
                        AgregarDisco(pc);
                        break;

                    case 4:
                        AgregarGPU(pc);
                        break;

                    case 5:
                        Console.WriteLine("\n--- CONFIGURACIÓN ---");
                        pc.Mostrar(1);
                        break;

                    case 6:
                        Console.WriteLine("\nTotal: $" + pc.ObtenerPrecio());
                        break;
                }

            } while (opcion != 0);
        }

        

        private void AgregarCPU(Componente pc)
        {
            Console.WriteLine("Procesador:");
            Console.WriteLine("1. Básico ($2000)");
            Console.WriteLine("2. Medio ($3500)");
            Console.WriteLine("3. Gamer ($6000)");

            int op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1:
                    pc.AgregarHijo(new Producto("CPU Básico", 2000, "Procesador"));
                    break;
                case 2:
                    pc.AgregarHijo(new Producto("Ryzen 5", 3500, "Procesador"));
                    break;
                case 3:
                    pc.AgregarHijo(new Producto("Ryzen 7", 6000, "Procesador"));
                    break;
            }
        }

        private void AgregarRAM(Componente pc)
        {
            Console.WriteLine("RAM:");
            Console.WriteLine("1. 8GB ($800)");
            Console.WriteLine("2. 16GB ($1200)");
            Console.WriteLine("3. 32GB ($2500)");

            int op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1:
                    pc.AgregarHijo(new Producto("8GB RAM", 800, "Memoria"));
                    break;
                case 2:
                    pc.AgregarHijo(new Producto("16GB RAM", 1200, "Memoria"));
                    break;
                case 3:
                    pc.AgregarHijo(new Producto("32GB RAM", 2500, "Memoria"));
                    break;
            }
        }

        private void AgregarDisco(Componente pc)
        {
            Console.WriteLine("Almacenamiento:");
            Console.WriteLine("1. HDD 1TB ($1000)");
            Console.WriteLine("2. SSD 1TB ($1800)");
            Console.WriteLine("3. SSD 2TB ($3000)");

            int op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1:
                    pc.AgregarHijo(new Producto("HDD 1TB", 1000, "Almacenamiento"));
                    break;
                case 2:
                    pc.AgregarHijo(new Producto("SSD 1TB", 1800, "Almacenamiento"));
                    break;
                case 3:
                    pc.AgregarHijo(new Producto("SSD 2TB", 3000, "Almacenamiento"));
                    break;
            }
        }

        private void AgregarGPU(Componente pc)
        {
            Console.WriteLine("Tarjeta gráfica:");
            Console.WriteLine("1. Integrada ($0)");
            Console.WriteLine("2. GTX ($4000)");
            Console.WriteLine("3. RTX ($8000)");

            int op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1:
                    pc.AgregarHijo(new Producto("Gráficos integrados", 0, "GPU"));
                    break;
                case 2:
                    pc.AgregarHijo(new Producto("GTX 1660", 4000, "GPU"));
                    break;
                case 3:
                    pc.AgregarHijo(new Producto("RTX 4060", 8000, "GPU"));
                    break;
            }
        }
    }
}