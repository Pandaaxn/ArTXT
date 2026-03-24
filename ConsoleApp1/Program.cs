using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {


            try
            {
                using (StreamReader reader = new StreamReader("Salida.txt"))
                {
                    string linea;
                    int contador = 1;

                    while ((linea = reader.ReadLine()) != null)
                    {
                        Console.WriteLine($"Línea {contador}: {linea}");
                        contador++;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocurrió un error al leer el archivo:");
                Console.WriteLine(ex.Message);
            }

        }

    }

}
