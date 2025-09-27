using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hospital_UML_practica2
{
    internal class Habitacion
    {
        public int Numero { get; set; }

        public int Cama { get; set; }

        public Paciente Paciente { get; set; }

        public string ObtenerDescripcion { get; set; }

        public string ObtenerDireccionCompleta()
        {
            return $"NUMERO : {this.Numero} - CAMA : {this.Cama} DESCRIPCION : {this.ObtenerDescripcion}";
        }
    }
}
