using Directorio.clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Directorio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Persona persona = new Persona();

            persona.setNombres("Marcos"); //metodos abstraccion//

            Console.WriteLine(persona.getNombres()); //metodos abstaccion//

            Console.ReadLine();

        }
    }
}
