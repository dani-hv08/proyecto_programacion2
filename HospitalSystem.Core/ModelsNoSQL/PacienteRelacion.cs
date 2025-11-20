using System.Collections.Generic;

namespace HospitalSystem.Core.ModelsNoSQL
{
    public class PacienteRelacion
    {
        public string IdPaciente { get; set; }

        public List<string> Citas { get; set; } = new();
        public List<string> Consultas { get; set; } = new();
        public string NotasEspeciales { get; set; }
    }
}
