using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listas
{
    internal class Acciones
    {
        private List<Automovil> lista=new List<Automovil>();
        Automovil a=new Automovil();

        public void AgregarAuto()
        {
            Console.WriteLine("marca");
            a.Marca=Console.ReadLine();
            Console.WriteLine("modelo");
            a.Modelo=Console.ReadLine();
            Console.WriteLine("año");
            a.Anio=Convert.ToInt32(Console.ReadLine());

            lista.Add(new Automovil(a.Marca,a.Modelo,a.Anio));
        }

        public void MostrarAuto()
        {
            foreach (Automovil auto in lista)
            {
                Console.WriteLine($"marca {auto.Marca}, modelo {auto.Modelo}, año {auto.Anio} ");
            }
        }

        public void EliminarAuto()
        {
            Console.WriteLine("Ingrese la marca del auto");
            string marcaEliminar = Console.ReadLine();
            Automovil autoeliminar =lista.FirstOrDefault(auto=>auto.Marca.ToLower() == marcaEliminar.ToLower());
            if (autoeliminar != null)
            {
                lista.Remove(autoeliminar);
                Console.WriteLine("autoeliminado");
            }
            else
            {
                Console.WriteLine("no se encontro esa marca");
            }
        }

        public void ActualizarAuto()
        {
            Console.WriteLine("ingrese el auto para actualizae");
            string marcaActualizar=Console.ReadLine();
            Automovil autoActualizarr=lista.FirstOrDefault(auto=>auto.Marca.ToLower()==marcaActualizar.ToLower());
            if (autoActualizarr != null)
            {
                Console.WriteLine("ingrese nuevo modelo");
                autoActualizarr.Modelo=Console.ReadLine();
                Console.WriteLine("ingrese año");
                autoActualizarr.Anio=Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("auto actualizado");
            }
            else
            {
                Console.WriteLine("no se encontro la marca");
            }
        }
    }
}
