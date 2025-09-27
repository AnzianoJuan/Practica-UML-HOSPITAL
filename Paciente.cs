using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hospital_UML_practica2
{
    internal class Paciente : Persona
    {
        public string NumeroHistoriaClinica  { get; set; }
        public override void MostrarDatos()
        {
            Console.WriteLine($"{this.NumeroHistoriaClinica}");
        }

        public void Registrarse(Hospital hospital)
        {
            hospital.AgregarPaciente(this);
        }
    }
}
