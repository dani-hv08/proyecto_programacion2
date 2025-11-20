using System.Collections.Generic;

namespace HospitalSystem.Core.Interfaces
{
    public interface IPacienteRelacionRepositoryNoSQL
    {
        void GuardarRelacion(string paciente, string relacionadoCon);
        IEnumerable<RelacionNoSQL> ObtenerRelaciones(string paciente);
    }

    public class RelacionNoSQL
    {
        public string Paciente { get; set; }
        public string RelacionadoCon { get; set; }
    }
}
