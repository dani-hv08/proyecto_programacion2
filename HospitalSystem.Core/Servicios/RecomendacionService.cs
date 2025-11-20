using System.Collections.Generic;
using HospitalSystem.Core.Interfaces;
using HospitalSystem.Core.Estructuras;

namespace HospitalSystem.Core.Servicios
{
    public class RecomendacionService : IRecomendacionService
    {
        private readonly Grafo _grafo;

        public RecomendacionService(Grafo grafo)
        {
            _grafo = grafo;
        }

        public List<string> ObtenerSugerencias(string idPaciente)
        {
            var nodos = _grafo.ObtenerConexiones(idPaciente);

            List<string> sugerencias = new();

            foreach (var nodo in nodos)
            {
                foreach (var sub in nodo.Conexiones)
                    sugerencias.Add(sub.Id);
            }

            return sugerencias;
        }
    }
}
