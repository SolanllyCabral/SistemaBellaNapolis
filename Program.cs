using System.Diagnostics;

namespace SistemaBellaNapolis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool realizarOrdenDeNuevo = true;

            List<string> ingredientesBase = new List<string> { "Tomate", "Mozzarella" };
            List<string> ingredientesVegetarianos = new List<string> { "Pimiento", "Tofu" };
            List<string> ingredientesNoVegetarianos = new List<string> { "Peperoni", "Jamón", "Salmón" };

            while (realizarOrdenDeNuevo)
            {
                Console.WriteLine("---------------------------------------");
                Console.WriteLine("Bienvenido al Sistema de Bella Napolis.");
                Console.WriteLine("---------------------------------------");
                Console.WriteLine("¿Qué tipo de pizza desea ordenar?");
                Console.WriteLine("Opción 1: Vegetariana");
                Console.WriteLine("Opción 2: No Vegetariana");
                Console.WriteLine("Opción 3: Salir");
                Console.WriteLine("Todas nuestras pizzas incluyen de base: Tomate y Mozzarella.");
                Console.WriteLine("");
                Console.WriteLine("Escriba una opción (1, 2 o 3):");

                int opcion = Convert.ToInt32(Console.ReadLine());
                string tipoPizza = "";
                string ingredienteSeleccionado = "";

                switch (opcion)
                {
                    case 1:
                        tipoPizza = "Vegetariana";
                        Console.WriteLine("");
                        Console.WriteLine("Ingredientes adicionales disponibles (Elegir solo un ingrediente):");

                        for (int i = 0; i < ingredientesVegetarianos.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {ingredientesVegetarianos[i]}");
                        }

                        int opcionVeg = Convert.ToInt32(Console.ReadLine());

                        if (opcionVeg >= 1 && opcionVeg <= ingredientesVegetarianos.Count)
                        {
                            ingredienteSeleccionado = ingredientesVegetarianos[opcionVeg - 1];
                        }
                        else
                        {
                            Console.WriteLine("Opción de ingrediente no válida.");
                            continue;
                        }
                        break;

                    case 2:
                        tipoPizza = "No Vegetariana";
                        Console.WriteLine("");
                        Console.WriteLine("Ingredientes adicionales disponibles (Elegir solo un ingrediente):");

                        for (int i = 0; i < ingredientesNoVegetarianos.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {ingredientesNoVegetarianos[i]}");
                        }

                        int opcionNoVeg = Convert.ToInt32(Console.ReadLine());

                        if (opcionNoVeg >= 1 && opcionNoVeg <= ingredientesNoVegetarianos.Count)
                        {
                            ingredienteSeleccionado = ingredientesNoVegetarianos[opcionNoVeg - 1];
                        }
                        else
                        {
                            Console.WriteLine("Opción de ingrediente no válida.");
                            continue;
                        }
                        break;

                    case 3:
                        Console.WriteLine("Gracias por usar el Sistema de Bella Napolis. ¡Hasta luego!");
                        return;

                    default:
                        Console.WriteLine("Opción no válida. Por favor, seleccione 1, 2 o 3.");
                        continue;
                }

                List<string> ingredientesPizza = new List<string>(ingredientesBase) { ingredienteSeleccionado };

                Console.WriteLine("");
                Console.WriteLine("---------------------------------------");
                Console.WriteLine($"Seleccionaste una pizza {tipoPizza} con los ingredientes:");

                foreach (string ingrediente in ingredientesPizza)
                {
                    Console.WriteLine($"- {ingrediente}");
                }

                Console.WriteLine("---------------------------------------");
                Console.WriteLine("");
                Console.WriteLine("Su orden es correcta? (S/N)");
                string orden = Console.ReadLine().ToUpper();

                if (orden == "S")
                {
                    Console.WriteLine("Su orden ha sido procesada. ¡Gracias por su compra!");
                    realizarOrdenDeNuevo = false;
                }
                else
                {
                    Console.WriteLine("La orden fue cancelada. Iniciando nuevamente...");
                    Console.ReadKey();
                }
            }
        }
    }
}