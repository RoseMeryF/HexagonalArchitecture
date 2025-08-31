using Nest;
using System;
using System.Collections.Generic;
using System.Linq;

namespace IntroArchitecture
{
    //Arquitectura en capas

    //Capa Data
    //Componente Names
    //Responsabilidad: Guardar y recuperar nombres
    public class Names
    {
        private readonly List<string> _names = new List<string>();

        public void VerLista()
        {
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("            Listado de nombres");
            Console.WriteLine("===========================================\n");
            if (!_names.Any())
            {
                Console.WriteLine("-No tienes ningún nombre guardado. </3 \n");
            }
            else
            {
                foreach (var name in _names)
                {

                    Console.WriteLine("-" + name);

                }
            }
        }

        public void Save(string name)
        {
            _names.Add(name);
        }
        public IEnumerable<string> GetAll()
        {
            return _names;
        }
        public void DateTimeNow()
        {
            Console.WriteLine(DateTime.Now);
        }
        public void Clear()
        {
            _names.Clear();
        }
        public void ClearConsole()
        {
            Console.Clear();
        }
    }

    //Capa Presentación
    //Componente SystemMain
    //Responsabilidad: Lógica de menú
    public class SystemMain
    {
        private Names _names;
        public SystemMain(Names names)
        {
            _names = names;
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("==========================================");
                Console.WriteLine("      Sistema de gestión de nombres");
                Console.WriteLine("==========================================");
                Console.WriteLine("\n Seleccione una opción:");
                Console.WriteLine("1. Agregar nombre");
                Console.WriteLine("2. Listar nombres");
                Console.WriteLine("3. Limpiar nombres");
                Console.WriteLine("4. Salir");
                Console.Write("Selecciona tú opción: ");
                var option = Console.ReadLine();
                Console.WriteLine("===========================================");

                switch (option)
                {
                    case "1":
                        Console.WriteLine("Ingrese un nombre:");
                        string name = Console.ReadLine();
                        if (name.ToLower() == "")
                        {
                            Console.WriteLine("No puedes guardar un nombre vacío.");
                            break;
                        }
                        else
                        {
                            _names.Save(name);
                            Console.WriteLine("Nombre guardado.");
                            Console.WriteLine("Quieres agregar otro nombre? (s/n)");
                            var res = Console.ReadLine();
                            while (res.ToLower() == "s")
                            {
                                Console.WriteLine("Ingrese un nombre:");
                                string name2 = Console.ReadLine();
                                _names.Save(name2);
                                Console.WriteLine("Nombre guardado.");
                                Console.WriteLine("¿Deseas agregar otro nombre? (s/n)");
                                res = Console.ReadLine();
                                if (res.ToLower() != "s")
                                {
                                    break;
                                }
                                _names.ClearConsole();
                            }
                        }
                        _names.ClearConsole();
                        break;
                    case "2":
                        Console.Write("Último registro: ");
                        _names.DateTimeNow();
                        _names.VerLista();
                        break;
                    case "3":
                        _names.Clear();
                        _names.ClearConsole();
                        Console.WriteLine("Nombres eliminados.");
                        break;
                    case "4":
                        _names.ClearConsole();
                        Console.WriteLine("Saliendo del sistema...");
                        return;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }
    }
    //Capa Aplicación
    //Componente Program
    //Punto de entrada de la aplicación
    public static class Program
    {
        public static void Main(string[] args)
        {
            var names = new Names();
            var menu = new SystemMain(names);
            menu.Run();
        }
    }
}
