using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace program
{
    internal class Program
    {
        static void Main(string[] args)
        {
		Console.WriteLine("Cuál es tu nombre?");
		string nombre = Console.ReadLine();

		Console.WriteLine($"Hola, {nombre}");
        }
    }

}