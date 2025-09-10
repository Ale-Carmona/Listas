using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listas
{
    internal class Automovil
    {
        public string Marca {  get; set; }
        public string Modelo { get; set; }
        public int Anio {  get; set; }

        public Automovil() { }
        public Automovil(string marca, string modelo, int anio)
        {
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
        }
    }
}
