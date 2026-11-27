# Unidad 4 · Tarea 4.2 — Árbol Binario de Búsqueda (ABB)

Proyecto académico en C# (.NET 8, Windows Forms) que implementa un **Árbol Binario de Búsqueda** construido con memoria dinámica. Incluye inserción, búsqueda, eliminación, recorridos en profundidad y una visualización gráfica del árbol.

**Autora:** Kenia Aide Martínez Vallesteros · **Matrícula:** I25050370

---

## Tabla de contenido

- [Objetivo](#objetivo)
- [Estructura del repositorio](#estructura-del-repositorio)
- [Fundamentos del ABB](#fundamentos-del-abb)
- [Operaciones implementadas](#operaciones-implementadas)
- [Funcionamiento de la aplicación](#funcionamiento-de-la-aplicación)
- [Requisitos](#requisitos)
- [Cómo ejecutar el proyecto](#cómo-ejecutar-el-proyecto)

---

## Objetivo

Practicar la organización y las operaciones de un árbol binario de búsqueda, comprendiendo cómo se mantiene su invariante de ordenamiento y cómo afecta la forma del árbol al costo de cada operación.

## Estructura del repositorio

```
Unidad4_T4.2/
├── Estructuras/
│   ├── NodoBinario.cs            # Nodo con Valor, Izquierdo y Derecho
│   └── ArbolBinarioBusqueda.cs   # Lógica del ABB: inserción, búsqueda, eliminación y recorridos
├── MainForm.cs                   # Interfaz gráfica, recorridos y dibujo del árbol
├── Program.cs                    # Punto de entrada de la aplicación
├── Unidad4_T4.2.csproj           # Proyecto Windows Forms (net8.0-windows)
├── Unidad4_T4.2.sln              # Solución de Visual Studio
└── README.md
```

## Fundamentos del ABB

Un ABB es un árbol binario en el que, para cada nodo:

- Todos los valores del **subárbol izquierdo** son **menores** que el valor del nodo.
- Todos los valores del **subárbol derecho** son **mayores** que el valor del nodo.

Esta propiedad permite descartar la mitad del árbol en cada comparación. En este proyecto **no se admiten valores duplicados**.

Cada `NodoBinario` se crea con `new` en el **Heap** y se enlaza con sus hijos mediante las referencias `Izquierdo` y `Derecho`, que valen `null` cuando no existe hijo.

## Operaciones implementadas

| Operación | Método | Descripción | Costo |
|---|---|---|---|
| Inserción | `Insertar(valor)` | Desciende desde la raíz hasta una posición libre. Rechaza duplicados. | O(h) |
| Búsqueda | `Buscar(valor)` | Compara con cada nodo y elige el subárbol correspondiente. | O(h) |
| Eliminación | `Eliminar(valor)` | Distingue tres casos: hoja, un solo hijo y dos hijos. | O(h) |
| Preorden | `Preorden()` | Raíz → izquierdo → derecho. | O(n) |
| Inorden | `Inorden()` | Izquierdo → raíz → derecho. Produce los valores **ordenados**. | O(n) |
| Postorden | `Postorden()` | Izquierdo → derecho → raíz. | O(n) |
| Altura | `Altura()` | Número de nodos en el camino más largo hasta una hoja. | O(n) |
| Limpieza | `Limpiar()` | Elimina todos los nodos. | O(1) |

> **h** es la altura del árbol. En el caso promedio con inserciones aleatorias, h es del orden de log n; en el peor caso, cuando los valores llegan ordenados, h = n y el árbol degenera en una lista.

### Eliminación en detalle

- **Caso 1 · Hoja:** el nodo se desconecta.
- **Caso 2 · Un hijo:** el hijo ocupa el lugar del nodo eliminado.
- **Caso 3 · Dos hijos:** el valor se reemplaza por su **sucesor inorden** (el mínimo del subárbol derecho), y luego se elimina ese sucesor, que tiene a lo sumo un hijo.

## Funcionamiento de la aplicación

| Control | Acción |
|---|---|
| **Valor** + **Insertar** | Agrega el entero indicado y muestra si fue insertado o si ya existía. |
| **Buscar** | Indica si el valor está presente en el árbol. |
| **Eliminar** | Elimina el valor indicado, si existe. |
| **Limpiar árbol** | Vacía el árbol. |
| **Recorrido preorden / inorden / postorden** | Muestra los valores en el orden correspondiente. |
| **Cargar ejemplo** | Carga la secuencia `50, 30, 70, 20, 40, 60, 80, 35, 45, 65`. |

El panel inferior dibuja el árbol: la posición horizontal de cada nodo sigue el orden inorden, de modo que no se superponen, y la vertical depende de su profundidad. La barra de estado muestra la cantidad de nodos y la altura actual.

Si el cuadro **Valor** no contiene un entero válido, la aplicación muestra una advertencia.

## Requisitos

- **Visual Studio** (2022 o posterior) con la carga de trabajo *Desarrollo de escritorio con .NET*.
- **.NET 8 SDK** con soporte para Windows (`net8.0-windows`).
- Sistema operativo **Windows**, requerido por Windows Forms.

## Cómo ejecutar el proyecto

1. Clona el repositorio:
   ```bash
   git clone https://github.com/kniaaide/Unidad4_T4.2.git
   ```
2. Abre `Unidad4_T4.2.sln` en Visual Studio.
3. Presiona **F5** (o *Depurar › Iniciar depuración*) para compilar y ejecutar.

También puede compilarse desde la terminal:

```bash
dotnet build Unidad4_T4.2.csproj
dotnet run --project Unidad4_T4.2.csproj
```
