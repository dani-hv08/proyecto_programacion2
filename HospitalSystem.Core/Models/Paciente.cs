using System;
using System.Collections.Generic;

namespace HospitalSystem.Core.Models
{
    public class Paciente
    {
        public string IdPaciente { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }

        // Para historial (estructura tipo pila)
        public List<Consulta> Historial { get; set; } = new();
    }

  
}
