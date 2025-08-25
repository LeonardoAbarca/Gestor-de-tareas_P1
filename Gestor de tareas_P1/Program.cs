using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Gestor_de_tareas_P1
{
    internal class Program
    {
        private static string[] opcionesMenu = new string[]
        {
            "Listado de Tareas",
            "Crear nueva tarea",
            "Eliminar una tarea",
            "Salir"
        };

        public static int x;
        public static int y;


        static void Main(string[] args)
        {
            bool loop = true;
            int counter = 0;
            ConsoleKeyInfo tecla;
            Console.CursorVisible = false;




            Console.WriteLine("Registrate para usar el servicio");
            Console.WriteLine("Por favor ingrese su nombre de usuario");
            string usuario = Console.ReadLine();


            Console.WriteLine("************************************************");
            Console.WriteLine("************************************************");
            Console.WriteLine("Bienvenido de nuevo " + usuario);


            Console.WriteLine("Menú de inicio " + System.Environment.NewLine);
            x = Console.CursorLeft;
            y = Console.CursorTop;
            String MenuRes = Menu(opcionesMenu, counter);

            while (loop)
            {
                while ((tecla = Console.ReadKey(true)).Key != ConsoleKey.Enter)
                {
                    switch (tecla.Key)
                    {
                        case ConsoleKey.DownArrow:
                            if (counter == opcionesMenu.Length - 1) continue;  
                            counter++;
                            break;
                        case ConsoleKey.UpArrow:
                            if (counter == 0) continue;
                            counter--;
                            break;
                        default:
                            break;
                    } 
                    Console.CursorLeft = x;
                    Console.CursorTop = y;
                    MenuRes = Menu(opcionesMenu, counter);
                }
                switch (counter)
                {
                    case 0:
                        
                        break;
                    case 1:
                       
                        break;
                    case 2:
                        continue;
                    case 3:
                        loop = false;
                        break;
                }

            }
        }
        private static string Menu(String[] items, int opciones)
        {
            string seleccion = string.Empty;
            int destacado = 0;
            Array.ForEach(items, elementos =>
            {
                if (destacado == opciones)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine(">" + elementos + "<");
                    Console.ForegroundColor= ConsoleColor.White;
                    Console.BackgroundColor= ConsoleColor.Black;
                    seleccion = elementos;
                }
                else
                {
                    Console.Write(new string(' ', Console.WindowWidth));
                    Console.CursorLeft = 0;
                    Console.WriteLine(elementos);
                }
                destacado++;
            });

            return seleccion;
        }
    }
}
