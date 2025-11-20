using System.Collections.Generic;

namespace HospitalSystem.Core.Interfaces
{
    public interface IRecomendacionService
    {
        List<string> ObtenerSugerencias(string idPaciente);
    }
}
