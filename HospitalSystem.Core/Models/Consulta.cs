using System;

namespace HospitalSystem.Core.Models
{
    public class Consulta
    {
        public string IdConsulta { get; set; }
        public string IdPaciente { get; set; }
        public string IdMedico { get; set; }

        public DateTime Fecha { get; set; }
        public string Diagnostico { get; set; }
        public string Tratamiento { get; set; }
        public string Notas { get; set; }
    }
}
