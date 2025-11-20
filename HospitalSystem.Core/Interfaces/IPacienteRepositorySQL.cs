using System.Collections.Generic;
using HospitalSystem.Core.Models;

namespace HospitalSystem.Core.Interfaces
{
    public interface IPacienteRepositorySQL
    {
        void Insertar(Paciente paciente);
        Paciente Buscar(string id);
        IEnumerable<Paciente> Listar();
        void Eliminar(string id);
    }
}
