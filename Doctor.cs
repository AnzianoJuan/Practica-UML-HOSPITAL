using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hospital_UML_practica2
{
    internal class Doctor : Persona
    {
        public short Legajo { get; set; }

        public string Especialidad { get; set; }

        public float Sueldo { get; set; }
        public override void MostrarDatos()
        {
            Console.WriteLine($" LEGAJO : {this.Legajo} - ESPECIALIDAD : {this.Especialidad} - SUELDO : {this.Sueldo}");
        }

        public void AsignarHospital(Hospital hospital)
        {
            hospital.AgregarDoctor(this);
        }
    }
}
