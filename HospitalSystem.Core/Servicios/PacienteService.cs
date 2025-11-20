using System.Collections.Generic;
using HospitalSystem.Core.Models;
using HospitalSystem.Core.Interfaces;

namespace HospitalSystem.Core.Servicios
{
    public class PacienteService : IPacienteService
    {
        private readonly Dictionary<string, Paciente> _pacientes = new();

        public void Registrar(Paciente paciente)
        {
            _pacientes[paciente.IdPaciente] = paciente;
        }

        public Paciente Buscar(string id)
        {
            return _pacientes.ContainsKey(id) ? _pacientes[id] : null;
        }

        public IEnumerable<Paciente> Listar()
        {
            return _pacientes.Values;
        }

        public void Eliminar(string id)
        {
            if (_pacientes.ContainsKey(id))
                _pacientes.Remove(id);
        }
    }
}
