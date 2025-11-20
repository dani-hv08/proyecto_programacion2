using System.Collections.Generic;
using HospitalSystem.Core.Models;

namespace HospitalSystem.Core.Interfaces
{
    public interface ICitaService
    {
        void AgendarNormal(Cita cita);
        void AgendarEmergencia(Cita cita);
        Cita AtenderSiguiente();
        IEnumerable<Cita> ListarCitasNormales();
    }
}
