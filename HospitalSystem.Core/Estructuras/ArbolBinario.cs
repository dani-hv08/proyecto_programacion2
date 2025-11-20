namespace HospitalSystem.Core.Estructuras
{
    public class NodoArbol<T>
    {
        public T Valor { get; set; }
        public NodoArbol<T> Izquierda { get; set; }
        public NodoArbol<T> Derecha { get; set; }

        public NodoArbol(T valor)
        {
            Valor = valor;
        }
    }

    public class ArbolBinario<T>
    {
        public NodoArbol<T> Raiz { get; private set; }

        public void Insertar(T valor)
        {
            Raiz = InsertarRec(Raiz, valor);
        }

        private NodoArbol<T> InsertarRec(NodoArbol<T> nodo, T valor)
        {
            if (nodo == null)
                return new NodoArbol<T>(valor);

            if (valor.GetHashCode() < nodo.Valor.GetHashCode())
                nodo.Izquierda = InsertarRec(nodo.Izquierda, valor);
            else
                nodo.Derecha = InsertarRec(nodo.Derecha, valor);

            return nodo;
        }
    }
}
