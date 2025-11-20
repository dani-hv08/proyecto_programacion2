using System.Collections.Generic;
using HospitalSystem.Core.Models;

namespace HospitalSystem.Core.Interfaces
{
	public interface IMedicoService
	{
		void Registrar(Medico medico);
		Medico Buscar(string id);
		IEnumerable<Medico> Listar();
		void Eliminar(string id);
	}
}
