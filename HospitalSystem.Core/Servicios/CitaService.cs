using System.Collections.Generic;
using HospitalSystem.Core.Models;
using HospitalSystem.Core.Interfaces;
using HospitalSystem.Core.Estructuras;

namespace HospitalSystem.Core.Servicios
{
    public class CitaService : ICitaService
    {
        private readonly List<Cita> _citasNormales = new();
        private readonly ColaPrioridad<Cita> _emergencias = new();

        public void AgendarNormal(Cita cita)
        {
            _citasNormales.Add(cita);
        }

        public void AgendarEmergencia(Cita cita)
        {
            _emergencias.Insertar(cita, cita.Prioridad);
        }

        public Cita AtenderSiguiente()
        {
            if (!_emergencias.EstaVacia())
                return _emergencias.Extraer();

            if (_citasNormales.Count > 0)
            {
                var primera = _citasNormales[0];
                _citasNormales.RemoveAt(0);
                return primera;
            }

            return null;
        }

        public IEnumerable<Cita> ListarCitasNormales()
        {
            return _citasNormales;
        }
    }
}
