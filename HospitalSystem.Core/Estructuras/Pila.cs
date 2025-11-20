using System.Collections.Generic;

namespace HospitalSystem.Core.Estructuras
{
    public class Pila<T>
    {
        private readonly Stack<T> _stack = new();

        public void Push(T item) => _stack.Push(item);

        public T Pop() => _stack.Pop();

        public T Peek() => _stack.Peek();

        public bool EstaVacia() => _stack.Count == 0;

        public int Count => _stack.Count;
    }
}
