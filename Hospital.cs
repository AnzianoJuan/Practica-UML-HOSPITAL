using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hospital_UML_practica2
{
    internal class Hospital
    {
        public string Nombre { get; set; }

        private List<Paciente> Pacientes;

        private List<Doctor> Doctores;

        private List<Habitacion> Habitaciones;

        public Hospital()
        {
            this.Pacientes = new List<Paciente>();
            this.Doctores = new List<Doctor>();
            this.Habitaciones = new List<Habitacion>();
        }

        public void AgregarPaciente(Paciente paciente)
        {
            this.Pacientes.Add(paciente);
        }

        public void AgregarDoctor(Doctor doctor)
        {
            this.Doctores.Add(doctor);
        }

        public void AgregarHabitacion(Habitacion habitacion) 
        {
            this.Habitaciones.Add(habitacion);
        }

    }
}
