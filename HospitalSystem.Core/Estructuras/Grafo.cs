using System.Collections.Generic;

namespace HospitalSystem.Core.Estructuras
{
    public class NodoGrafo
    {
        public string Id { get; set; }
        public List<NodoGrafo> Conexiones { get; set; } = new();

        public NodoGrafo(string id)
        {
            Id = id;
        }
    }

    public class Grafo
    {
        private readonly Dictionary<string, NodoGrafo> nodos =
            new Dictionary<string, NodoGrafo>();

        public void AgregarNodo(string id)
        {
            if (!nodos.ContainsKey(id))
                nodos[id] = new NodoGrafo(id);
        }

        public void Conectar(string a, string b)
        {
            AgregarNodo(a);
            AgregarNodo(b);

            nodos[a].Conexiones.Add(nodos[b]);
        }

        public List<NodoGrafo> ObtenerConexiones(string id)
        {
            return nodos.ContainsKey(id) ? nodos[id].Conexiones : new();
        }
    }
}
