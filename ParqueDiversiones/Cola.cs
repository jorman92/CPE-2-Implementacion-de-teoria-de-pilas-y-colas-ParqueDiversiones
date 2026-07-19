using System.Collections;

namespace ParqueDiversiones
{
    /// <summary>
    /// Implementación de una cola genérica usando un ArrayList.
    /// Principio FIFO (First In, First Out).
    /// </summary>
    public class Cola<T>
    {
        private readonly ArrayList _elementos;
        private const int CapacidadMaxima = 100;

        public Cola()
        {
            _elementos = new ArrayList();
        }

        /// <summary>
        /// Agrega un elemento al final de la cola.
        /// </summary>
        public void Encolar(T elemento)
        {
            if (_elementos.Count >= CapacidadMaxima)
            {
                throw new InvalidOperationException(
                    $"La cola ha alcanzado su capacidad máxima de {CapacidadMaxima} elementos.");
            }
            _elementos.Add(elemento);
        }

        /// <summary>
        /// Elimina y retorna el elemento al inicio de la cola.
        /// </summary>
        public T Desencolar()
        {
            if (EstaVacia())
            {
                throw new InvalidOperationException("No se puede desencolar de una cola vacía.");
            }
            T elemento = (T)_elementos[0];
            _elementos.RemoveAt(0);
            return elemento;
        }

        /// <summary>
        /// Retorna el elemento al inicio sin eliminarlo.
        /// </summary>
        public T VerInicio()
        {
            if (EstaVacia())
            {
                throw new InvalidOperationException("La cola está vacía.");
            }
            return (T)_elementos[0];
        }

        /// <summary>
        /// Retorna el elemento al final sin eliminarlo.
        /// </summary>
        public T? VerFinal()
        {
            if (EstaVacia())
            {
                throw new InvalidOperationException("La cola está vacía.");
            }
            return (T)_elementos[_elementos.Count - 1];
        }

        /// <summary>
        /// Verifica si la cola está vacía.
        /// </summary>
        public bool EstaVacia() => _elementos.Count == 0;

        /// <summary>
        /// Retorna la cantidad de elementos en la cola.
        /// </summary>
        public int Tamano => _elementos.Count;

        /// <summary>
        /// Retorna todos los elementos de la cola en orden FIFO.
        /// </summary>
        public List<T> ObtenerTodos()
        {
            List<T> elementos = new List<T>();
            foreach (T elemento in _elementos)
            {
                elementos.Add(elemento);
            }
            return elementos;
        }

        /// <summary>
        /// Limpia todos los elementos de la cola.
        /// </summary>
        public void Limpiar() => _elementos.Clear();
    }
}