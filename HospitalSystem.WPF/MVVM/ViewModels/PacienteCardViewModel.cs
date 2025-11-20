using System;
using HospitalSystem.Core.Models; // tu modelo Paciente en Core
using HospitalSystem.WPF.MVVM.ViewModels;

namespace HospitalSystem.WPF.MVVM.ViewModels
{
    public class PacienteCardViewModel : BaseViewModel
    {
        public string IdPaciente { get; }
        public string Nombre { get; }
        public string Apellido { get; }
        public DateTime FechaNacimiento { get; }
        public string Telefono { get; }
        public string Direccion { get; }

        // Edad calculada SIEMPRE que se pida
        public int Edad
        {
            get
            {
                var hoy = DateTime.Today;
                var edad = hoy.Year - FechaNacimiento.Year;
                if (FechaNacimiento.Date > hoy.AddYears(-edad))
                    edad--;
                return edad;
            }
        }

        public string NombreCompleto => $"{Nombre} {Apellido}";

        public PacienteCardViewModel(Paciente p)
        {
            IdPaciente = p.IdPaciente;
            Nombre = p.Nombre;
            Apellido = p.Apellido;
            FechaNacimiento = p.FechaNacimiento;
            Telefono = p.Telefono;
            Direccion = p.Direccion;
        }
    }
}
