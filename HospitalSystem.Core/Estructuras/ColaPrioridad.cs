using System.Collections.Generic;

namespace HospitalSystem.Core.Estructuras
{
    public class ColaPrioridad<T>
    {
        private readonly PriorityQueue<T, int> _cola = new();

        public void Insertar(T elemento, int prioridad)
        {
            _cola.Enqueue(elemento, prioridad);
        }

        public T Extraer()
        {
            return _cola.Dequeue();
        }

        public bool EstaVacia()
        {
            return _cola.Count == 0;
        }
    }
}
