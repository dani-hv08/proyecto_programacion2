using System.Collections.Generic;
using HospitalSystem.Core.Models;
using HospitalSystem.Core.Interfaces;

namespace HospitalSystem.Core.Servicios
{
    public class MedicoService : IMedicoService
    {
        private readonly Dictionary<string, Medico> _medicos = new();

        public void Registrar(Medico medico)
        {
            _medicos[medico.IdMedico] = medico;
        }

        public Medico Buscar(string id)
        {
            return _medicos.ContainsKey(id) ? _medicos[id] : null;
        }

        public IEnumerable<Medico> Listar()
        {
            return _medicos.Values;
        }

        public void Eliminar(string id)
        {
            if (_medicos.ContainsKey(id))
                _medicos.Remove(id);
        }
    }
}
