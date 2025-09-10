using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Acciones acciones = new Acciones();

            while (true)
            {
                switch (menu())
                {
                    case 1:
                        acciones.AgregarAuto();
                        break;
                    case 2:
                        acciones.MostrarAuto();
                        break;
                    case 3:
                        acciones.EliminarAuto();
                        break;
                    case 4:
                        acciones.AgregarAuto();
                        break;

                    default:
                        break;

                }

            }
        }

        static int menu()
        {
            Console.WriteLine("1) AgregarAuto");
            Console.WriteLine("2) MostrarAuto");
            Console.WriteLine("3) EliminarAuto");
            Console.WriteLine("4) ActializarAuto");

            int opc = Convert.ToInt32(Console.ReadLine());
            return opc;
        }
    }
}
