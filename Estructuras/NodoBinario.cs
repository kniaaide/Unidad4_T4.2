namespace Unidad4.ABB.Estructuras
{
    /// <summary>
    /// Nodo de un árbol binario. Cada instancia vive en el Heap y se enlaza con
    /// sus hijos mediante las referencias Izquierdo y Derecho (null si no existe hijo).
    /// </summary>
    public class NodoBinario
    {
        /// <summary>Valor almacenado en el nodo (clave de ordenamiento).</summary>
        public int Valor { get; set; }

        /// <summary>Subárbol izquierdo: contiene valores menores que Valor.</summary>
        public NodoBinario? Izquierdo { get; set; }

        /// <summary>Subárbol derecho: contiene valores mayores que Valor.</summary>
        public NodoBinario? Derecho { get; set; }

        public NodoBinario(int valor)
        {
            Valor = valor;
        }
    }
}
