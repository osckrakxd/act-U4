using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace act_U4
{
    // 1. MODELO DE DATOS
    public class Venta
    {
        public string Producto { get; set; }
        public string Categoria { get; set; }
        public decimal Monto { get; set; }

        public Venta(string producto, string categoria, decimal monto)
        {
            Producto = producto;
            Categoria = categoria;
            Monto = monto;
        }
    }

    // 2. FORMULARIO
    public partial class Form1 : Form
    {
        private DataGridView gridReporte;
        private Chart graficoReporte;
        private Label lblTitulo;

        public Form1()
        {
            InitializeComponent();
            ConfigurarInterfaz();
            GenerarReportes();
        }

        private void ConfigurarInterfaz()
        {
            this.Size = new Size(1100, 650); // Hice la ventana un poco más grande
            this.Text = "Sistema de Reportes - Act U4";
            this.StartPosition = FormStartPosition.CenterScreen;

            // Título
            lblTitulo = new Label();
            lblTitulo.Text = "Dashboard de Ventas (Análisis de Mercado)";
            lblTitulo.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 10);
            this.Controls.Add(lblTitulo);

            // A. TABLA
            gridReporte = new DataGridView();
            gridReporte.Location = new Point(20, 50);
            gridReporte.Size = new Size(450, 500);
            gridReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridReporte.ReadOnly = true;
            this.Controls.Add(gridReporte);

            // B. GRÁFICO
            graficoReporte = new Chart();
            graficoReporte.Location = new Point(500, 50);
            graficoReporte.Size = new Size(550, 500); // Gráfico más ancho para que quepa la leyenda

            ChartArea area = new ChartArea();
            graficoReporte.ChartAreas.Add(area);

            Legend leyenda = new Legend();
            leyenda.Docking = Docking.Right; // Ponemos la leyenda a la derecha
            graficoReporte.Legends.Add(leyenda);

            graficoReporte.Titles.Add("Distribución de Ventas (%)");

            this.Controls.Add(graficoReporte);

            // C. BOTÓN DE INFORMACIÓN (El requisito teórico)
            Button btnInfo = new Button();
            btnInfo.Text = "Ver Descripción y Ventajas";
            btnInfo.Size = new Size(200, 40);
            btnInfo.Location = new Point(20, 560);
            btnInfo.Click += (s, e) =>
            {
                MessageBox.Show(
                    "A. MODO TABULAR:\nPermite ver detalles exactos.\n\n" +
                    "B. GRÁFICAS:\nMuestra porcentajes para comparar categorías rápidamente.\n\n" +
                    "C. JERARQUÍA:\nVerde: Ventas Altas (>$1000).",
                    "Información del Reporte");
            };
            this.Controls.Add(btnInfo);
        }

        private void GenerarReportes()
        {
            // --- CAMBIO 1: AGREGUÉ MÁS CATEGORÍAS ---
            List<Venta> listaVentas = new List<Venta>
            {
                new Venta("Laptop Gamer", "Electrónica", 1500.00m),
                new Venta("Silla Ergonómica", "Muebles", 3500.00m),      // Nueva Categoría
                new Venta("Licencia Windows", "Software", 150.00m),
                new Venta("Servidor Datos", "Infraestructura", 4500.00m),
                new Venta("Paquete Hojas", "Papelería", 45.00m),         // Nueva Categoría
                new Venta("Escritorio L", "Muebles", 1200.00m),          // Nueva Categoría
                new Venta("Monitor 24'", "Electrónica", 300.00m),
                new Venta("Teclado RGB", "Accesorios", 80.00m),
                new Venta("Consultoría IT", "Servicios", 2000.00m),
                new Venta("Plumas Negras", "Papelería", 20.00m)          // Nueva Categoría
            };

            // Llenar Tabla
            gridReporte.DataSource = listaVentas;
            if (gridReporte.Columns["Monto"] != null)
                gridReporte.Columns["Monto"].DefaultCellStyle.Format = "C2";

            // --- CAMBIO 2: GRÁFICO DE PASTEL (PIE) ---
            graficoReporte.Series.Clear();
            Series serie = new Series("Ventas");

            // Aquí definimos que sea de PAY (Pie)
            serie.ChartType = SeriesChartType.Pie;

            // --- CAMBIO 3: MOSTRAR PORCENTAJES ---
            // #PERCENT muestra el % calculado automáticamente (ej: 35%)
            // #VALX muestra el nombre de la categoría en la leyenda
            serie.Label = "#PERCENT";
            serie.LegendText = "#VALX";

            var datosParaGrafico = listaVentas
                .GroupBy(v => v.Categoria)
                .Select(g => new { Categoria = g.Key, Total = g.Sum(v => v.Monto) })
                .ToList();

            foreach (var item in datosParaGrafico)
            {
                serie.Points.AddXY(item.Categoria, item.Total);
            }
            graficoReporte.Series.Add(serie);

            // Colores de Jerarquía
            AplicarEstiloJerarquico();
        }

        private void AplicarEstiloJerarquico()
        {
            gridReporte.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewRow fila in gridReporte.Rows)
                {
                    var venta = fila.DataBoundItem as Venta;
                    if (venta != null)
                    {
                        if (venta.Monto > 1000)
                        {
                            fila.DefaultCellStyle.BackColor = Color.LightGreen;
                            fila.DefaultCellStyle.Font = new Font(gridReporte.Font, FontStyle.Bold);
                        }
                        else if (venta.Monto < 50)
                        {
                            fila.DefaultCellStyle.BackColor = Color.WhiteSmoke;
                            fila.DefaultCellStyle.ForeColor = Color.Gray;
                        }
                    }
                }
            };
        }
    }
}