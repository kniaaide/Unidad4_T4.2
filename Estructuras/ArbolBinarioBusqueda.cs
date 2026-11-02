using System;
using System.Collections.Generic;

namespace Unidad4.ABB.Estructuras
{
    /// <summary>
    /// Árbol Binario de Búsqueda (ABB) construido con memoria dinámica.
    /// Invariante: para todo nodo, los valores del subárbol izquierdo son menores
    /// y los del derecho son mayores. No se admiten valores repetidos.
    /// Todas las operaciones se programan desde cero, sin colecciones de búsqueda nativas.
    /// </summary>
    public class ArbolBinarioBusqueda
    {
        /// <summary>Nodo raíz del árbol (null cuando el árbol está vacío).</summary>
        public NodoBinario? Raiz { get; private set; }

        /// <summary>Número de nodos almacenados.</summary>
        public int Cantidad { get; private set; }

        public bool EstaVacio => Raiz == null;

        // ---------- 1. Inserción ----------

        /// <summary>
        /// Inserta un valor de forma iterativa. Recorre desde la raíz comparando
        /// y se detiene en la posición vacía donde corresponde el nuevo nodo.
        /// Retorna false si el valor ya existía (no se permiten duplicados).
        /// Costo: O(h), donde h es la altura del árbol.
        /// </summary>
        public bool Insertar(int valor)
        {
            if (Raiz == null)
            {
                Raiz = new NodoBinario(valor);
                Cantidad++;
                return true;
            }

            NodoBinario actual = Raiz;
            while (true)
            {
                if (valor == actual.Valor)
                {
                    return false;                       // Duplicado: no se inserta
                }

                if (valor < actual.Valor)
                {
                    if (actual.Izquierdo == null)
                    {
                        actual.Izquierdo = new NodoBinario(valor);   // Posición libre encontrada
                        Cantidad++;
                        return true;
                    }
                    actual = actual.Izquierdo;          // Descender a la izquierda
                }
                else
                {
                    if (actual.Derecho == null)
                    {
                        actual.Derecho = new NodoBinario(valor);
                        Cantidad++;
                        return true;
                    }
                    actual = actual.Derecho;            // Descender a la derecha
                }
            }
        }

        // ---------- 2. Búsqueda ----------

        /// <summary>
        /// Busca un valor descendiendo por el árbol según la comparación con cada nodo.
        /// Costo: O(h).
        /// </summary>
        public bool Buscar(int valor)
        {
            NodoBinario? actual = Raiz;
            while (actual != null)
            {
                if (valor == actual.Valor)
                {
                    return true;
                }
                actual = valor < actual.Valor ? actual.Izquierdo : actual.Derecho;
            }
            return false;
        }

        // ---------- 3. Eliminación ----------

        /// <summary>
        /// Elimina un valor. Considera los tres casos:
        /// 1) Hoja: se desconecta el nodo.
        /// 2) Un solo hijo: el hijo ocupa el lugar del nodo eliminado.
        /// 3) Dos hijos: se reemplaza el valor por su sucesor inorden (el mínimo del
        ///    subárbol derecho) y luego se elimina ese sucesor, que tiene a lo sumo un hijo.
        /// Retorna false si el valor no existe.
        /// </summary>
        public bool Eliminar(int valor)
        {
            Raiz = EliminarRecursivo(Raiz, valor, out bool eliminado);
            if (eliminado)
            {
                Cantidad--;
            }
            return eliminado;
        }

        private static NodoBinario? EliminarRecursivo(NodoBinario? nodo, int valor, out bool eliminado)
        {
            if (nodo == null)
            {
                eliminado = false;                      // Valor no encontrado
                return null;
            }

            if (valor < nodo.Valor)
            {
                nodo.Izquierdo = EliminarRecursivo(nodo.Izquierdo, valor, out eliminado);
                return nodo;
            }

            if (valor > nodo.Valor)
            {
                nodo.Derecho = EliminarRecursivo(nodo.Derecho, valor, out eliminado);
                return nodo;
            }

            // El nodo actual contiene el valor a eliminar.
            eliminado = true;

            // Caso 1: nodo hoja.
            if (nodo.Izquierdo == null && nodo.Derecho == null)
            {
                return null;
            }

            // Caso 2: un solo hijo; el hijo sube a la posición del nodo.
            if (nodo.Izquierdo == null)
            {
                return nodo.Derecho;
            }
            if (nodo.Derecho == null)
            {
                return nodo.Izquierdo;
            }

            // Caso 3: dos hijos. Se copia el sucesor inorden y se elimina del subárbol derecho.
            NodoBinario sucesor = Minimo(nodo.Derecho);
            nodo.Valor = sucesor.Valor;
            nodo.Derecho = EliminarRecursivo(nodo.Derecho, sucesor.Valor, out _);
            return nodo;
        }

        private static NodoBinario Minimo(NodoBinario nodo)
        {
            while (nodo.Izquierdo != null)
            {
                nodo = nodo.Izquierdo;
            }
            return nodo;
        }

        // ---------- 4. Recorridos en profundidad ----------

        /// <summary>Preorden: raíz, subárbol izquierdo, subárbol derecho.</summary>
        public List<int> Preorden()
        {
            var resultado = new List<int>();
            RecorrerPreorden(Raiz, resultado);
            return resultado;
        }

        /// <summary>Inorden: subárbol izquierdo, raíz, subárbol derecho. Produce los valores ordenados.</summary>
        public List<int> Inorden()
        {
            var resultado = new List<int>();
            RecorrerInorden(Raiz, resultado);
            return resultado;
        }

        /// <summary>Postorden: subárbol izquierdo, subárbol derecho, raíz.</summary>
        public List<int> Postorden()
        {
            var resultado = new List<int>();
            RecorrerPostorden(Raiz, resultado);
            return resultado;
        }

        private static void RecorrerPreorden(NodoBinario? nodo, List<int> salida)
        {
            if (nodo == null) return;
            salida.Add(nodo.Valor);
            RecorrerPreorden(nodo.Izquierdo, salida);
            RecorrerPreorden(nodo.Derecho, salida);
        }

        private static void RecorrerInorden(NodoBinario? nodo, List<int> salida)
        {
            if (nodo == null) return;
            RecorrerInorden(nodo.Izquierdo, salida);
            salida.Add(nodo.Valor);
            RecorrerInorden(nodo.Derecho, salida);
        }

        private static void RecorrerPostorden(NodoBinario? nodo, List<int> salida)
        {
            if (nodo == null) return;
            RecorrerPostorden(nodo.Izquierdo, salida);
            RecorrerPostorden(nodo.Derecho, salida);
            salida.Add(nodo.Valor);
        }

        // ---------- Utilidades ----------

        /// <summary>Altura del árbol: número de nodos en el camino más largo desde la raíz hasta una hoja.</summary>
        public int Altura() => CalcularAltura(Raiz);

        private static int CalcularAltura(NodoBinario? nodo)
        {
            if (nodo == null) return 0;
            return 1 + Math.Max(CalcularAltura(nodo.Izquierdo), CalcularAltura(nodo.Derecho));
        }

        /// <summary>Elimina todos los nodos del árbol.</summary>
        public void Limpiar()
        {
            Raiz = null;
            Cantidad = 0;
        }
    }
}
