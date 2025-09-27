using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hospital_UML_practica2
{
    internal abstract class Persona
    {
        public string Nombre { get; set; }

        public string Apellido { get; set; }

        public long Dni { get; set; }

        public string ObtenerNombreCompleto()
        {
            return $"NOMBRE : {this.Nombre} - DNI : {this.Dni}";
        }

        public abstract void MostrarDatos();


    }
}
