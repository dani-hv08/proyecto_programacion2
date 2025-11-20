using System;

namespace HospitalSystem.Core.Models
{
	public class Cita
	{
		public string IdCita { get; set; }
		public string IdPaciente { get; set; }
		public string IdMedico { get; set; }

		public DateTime Fecha { get; set; }
		public string Tipo { get; set; } // NORMAL o EMERGENCIA
		public int Prioridad { get; set; }
	}
}
