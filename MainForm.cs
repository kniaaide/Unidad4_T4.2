using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Unidad4.ABB.Estructuras;

namespace Unidad4.ABB
{
    /// <summary>
    /// Interfaz de la Tarea 4.2. Permite insertar, buscar y eliminar valores en un
    /// Árbol Binario de Búsqueda, mostrar los recorridos y dibujar el árbol.
    /// </summary>
    public class MainForm : Form
    {
        /// <summary>Estructura que se visualiza y manipula.</summary>
        private ArbolBinarioBusqueda _arbol = new ArbolBinarioBusqueda();

        private readonly Label lblValor = new Label { Text = "Valor:", Location = new Point(20, 22), AutoSize = true };
        private readonly TextBox txtValor = new TextBox { Location = new Point(70, 18), Size = new Size(120, 25) };
        private readonly Button btnInsertar = new Button { Text = "Insertar", Location = new Point(200, 16), Size = new Size(110, 30) };
        private readonly Button btnBuscar = new Button { Text = "Buscar", Location = new Point(320, 16), Size = new Size(110, 30) };
        private readonly Button btnEliminar = new Button { Text = "Eliminar", Location = new Point(440, 16), Size = new Size(110, 30) };
        private readonly Button btnLimpiar = new Button { Text = "Limpiar árbol", Location = new Point(560, 16), Size = new Size(120, 30) };

        private readonly Button btnPreorden = new Button { Text = "Recorrido preorden", Location = new Point(20, 58), Size = new Size(170, 30) };
        private readonly Button btnInorden = new Button { Text = "Recorrido inorden", Location = new Point(200, 58), Size = new Size(170, 30) };
        private readonly Button btnPostorden = new Button { Text = "Recorrido postorden", Location = new Point(380, 58), Size = new Size(170, 30) };
        private readonly Button btnEjemplo = new Button { Text = "Cargar ejemplo", Location = new Point(560, 58), Size = new Size(120, 30) };

        private readonly TextBox txtSalida = new TextBox
        {
            Location = new Point(20, 100),
            Size = new Size(740, 100),
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical
        };

        private readonly Panel pnlArbol = new Panel
        {
            Location = new Point(20, 210),
            Size = new Size(740, 330),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White,
            AutoScroll = true
        };

        private readonly Label lblInfo = new Label { Location = new Point(20, 552), Size = new Size(740, 22) };

        // Secuencia de prueba documentada en el reporte (ver Documentos).
        private static readonly int[] Ejemplo = { 50, 30, 70, 20, 40, 60, 80, 35, 45, 65 };

        public MainForm()
        {
            Text = "Unidad 4 - Tarea 4.2: Árbol Binario de Búsqueda";
            ClientSize = new Size(790, 590);
            StartPosition = FormStartPosition.CenterScreen;

            Controls.AddRange(new Control[]
            {
                lblValor, txtValor, btnInsertar, btnBuscar, btnEliminar, btnLimpiar,
                btnPreorden, btnInorden, btnPostorden, btnEjemplo,
                txtSalida, pnlArbol, lblInfo
            });

            btnInsertar.Click += (s, e) => Insertar();
            btnBuscar.Click += (s, e) => Buscar();
            btnEliminar.Click += (s, e) => Eliminar();
            btnLimpiar.Click += (s, e) => { _arbol.Limpiar(); Mostrar("Árbol vacío."); };
            btnPreorden.Click += (s, e) => MostrarRecorrido("Preorden", _arbol.Preorden());
            btnInorden.Click += (s, e) => MostrarRecorrido("Inorden", _arbol.Inorden());
            btnPostorden.Click += (s, e) => MostrarRecorrido("Postorden", _arbol.Postorden());
            btnEjemplo.Click += (s, e) => CargarEjemplo();
            pnlArbol.Paint += DibujarArbol;

            Mostrar("Inserte valores enteros o cargue el ejemplo.");
        }

        // ---------- Acciones ----------

        private void Insertar()
        {
            if (!LeerValor(out int valor)) return;

            bool insertado = _arbol.Insertar(valor);
            Mostrar(insertado
                ? $"Se insertó el valor {valor}."
                : $"El valor {valor} ya existe; no se admiten duplicados.");
            txtValor.Clear();
        }

        private void Buscar()
        {
            if (!LeerValor(out int valor)) return;

            bool encontrado = _arbol.Buscar(valor);
            Mostrar(encontrado
                ? $"El valor {valor} SÍ está en el árbol."
                : $"El valor {valor} NO está en el árbol.");
        }

        private void Eliminar()
        {
            if (!LeerValor(out int valor)) return;

            bool eliminado = _arbol.Eliminar(valor);
            Mostrar(eliminado
                ? $"Se eliminó el valor {valor}."
                : $"El valor {valor} no existe en el árbol.");
            txtValor.Clear();
        }

        private void CargarEjemplo()
        {
            _arbol.Limpiar();
            foreach (int v in Ejemplo)
            {
                _arbol.Insertar(v);
            }
            Mostrar($"Ejemplo cargado: {string.Join(", ", Ejemplo)}.");
        }

        private void MostrarRecorrido(string nombre, List<int> valores)
        {
            Mostrar(valores.Count == 0
                ? $"{nombre}: (árbol vacío)"
                : $"{nombre}: {string.Join(" ", valores)}");
        }

        /// <summary>Lee el valor del cuadro de texto y avisa si no es un entero válido.</summary>
        private bool LeerValor(out int valor)
        {
            if (int.TryParse(txtValor.Text.Trim(), out valor)) return true;

            MessageBox.Show(this, "Ingrese un número entero válido.", "Entrada no válida",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void Mostrar(string mensaje)
        {
            txtSalida.Text = mensaje;
            lblInfo.Text = $"Nodos: {_arbol.Cantidad}   |   Altura: {_arbol.Altura()}";
            pnlArbol.Invalidate();
        }

        // ---------- Dibujo ----------

        /// <summary>
        /// Asigna a cada nodo una posición: x según el orden inorden (así los nodos
        /// no se superponen) y y según la profundidad.
        /// </summary>
        private void DibujarArbol(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if (_arbol.Raiz == null)
            {
                g.DrawString("Árbol vacío", Font, Brushes.Gray, 10, 10);
                return;
            }

            var posiciones = new Dictionary<NodoBinario, Point>();
            int contador = 0;
            CalcularPosiciones(_arbol.Raiz, 0, ref contador, posiciones);

            // Aristas primero, para que los nodos queden encima.
            using var lapiz = new Pen(Color.Gray, 1.5f);
            foreach (var par in posiciones)
            {
                if (par.Key.Izquierdo != null)
                    g.DrawLine(lapiz, par.Value, posiciones[par.Key.Izquierdo]);
                if (par.Key.Derecho != null)
                    g.DrawLine(lapiz, par.Value, posiciones[par.Key.Derecho]);
            }

            const int radio = 16;
            foreach (var par in posiciones)
            {
                Point p = par.Value;
                g.FillEllipse(Brushes.LightSteelBlue, p.X - radio, p.Y - radio, 2 * radio, 2 * radio);
                g.DrawEllipse(Pens.Black, p.X - radio, p.Y - radio, 2 * radio, 2 * radio);
                string texto = par.Key.Valor.ToString();
                SizeF medida = g.MeasureString(texto, Font);
                g.DrawString(texto, Font, Brushes.Black, p.X - medida.Width / 2, p.Y - medida.Height / 2);
            }
        }

        private static void CalcularPosiciones(NodoBinario? nodo, int profundidad, ref int contador,
                                               Dictionary<NodoBinario, Point> posiciones)
        {
            if (nodo == null) return;

            CalcularPosiciones(nodo.Izquierdo, profundidad + 1, ref contador, posiciones);
            posiciones[nodo] = new Point(30 + contador * 40, 30 + profundidad * 60);
            contador++;
            CalcularPosiciones(nodo.Derecho, profundidad + 1, ref contador, posiciones);
        }
    }
}
