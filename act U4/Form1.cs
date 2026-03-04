using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace act_U4
{
    // --- CLASES DE DATOS ---
    public class Venta
    {
        public int IdProducto { get; set; }
        public string Producto { get; set; }
        public string Categoria { get; set; }
        public decimal Monto { get; set; }
    }

    public class ProductoInventario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
    }

    public partial class Form1 : Form
    {
        // --- CONTROLES ---
        private DataGridView gridInventario;
        private DataGridView gridVentas;
        private Chart graficoReporte;
        private TextBox txtIdVenta;

        // --- LISTAS DE DATOS ---
        private List<Venta> listaVentasRealizadas;
        private List<ProductoInventario> catalogo;

        public Form1()
        {
            InitializeComponent();
            InicializarDatos();
            ConfigurarInterfaz();
            ActualizarReportes();
        }

        private void InicializarDatos()
        {
            // CARGAMOS EL CATÁLOGO
            catalogo = new List<ProductoInventario>
            {
                new ProductoInventario { Id=1, Nombre="Laptop Gamer", Categoria="Electrónica", Precio=1500m },
                new ProductoInventario { Id=2, Nombre="Monitor 4K", Categoria="Electrónica", Precio=4500m },
                new ProductoInventario { Id=3, Nombre="Tablet Pro", Categoria="Electrónica", Precio=2200m },
                new ProductoInventario { Id=4, Nombre="Mouse Pad", Categoria="Accesorios", Precio=15m },
                new ProductoInventario { Id=5, Nombre="Teclado Mecánico", Categoria="Accesorios", Precio=120m },
                new ProductoInventario { Id=6, Nombre="Webcam HD", Categoria="Accesorios", Precio=65m },
                new ProductoInventario { Id=7, Nombre="Cable HDMI", Categoria="Accesorios", Precio=20m },
                new ProductoInventario { Id=8, Nombre="Servidor Datos", Categoria="Infraestructura", Precio=5500m },
                new ProductoInventario { Id=9, Nombre="Router WiFi 6", Categoria="Infraestructura", Precio=350m },
                new ProductoInventario { Id=10, Nombre="Silla Oficina", Categoria="Muebles", Precio=3500m },
                new ProductoInventario { Id=11, Nombre="Escritorio L", Categoria="Muebles", Precio=1800m },
                new ProductoInventario { Id=12, Nombre="Paquete Hojas", Categoria="Papelería", Precio=45m },
                new ProductoInventario { Id=13, Nombre="Caja Plumas", Categoria="Papelería", Precio=12m },
                new ProductoInventario { Id=14, Nombre="Antivirus 1 Año", Categoria="Software", Precio=600m },
                new ProductoInventario { Id=15, Nombre="Soporte Técnico", Categoria="Servicios", Precio=800m }
            };

            listaVentasRealizadas = new List<Venta>();
        }

        private void ConfigurarInterfaz()
        {
            this.Size = new Size(1350, 750); // Un poco más ancho
            this.Text = "Sistema de Gestión de Ventas - Act U4";
            this.StartPosition = FormStartPosition.CenterScreen;

            // --- TÍTULO ---
            Label lblTitulo = new Label();
            lblTitulo.Text = "PUNTO DE VENTA Y REPORTES";
            lblTitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold); // Letra más bonita
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 10);
            this.Controls.Add(lblTitulo);

            // --- ZONA DE CAJA (ARREGLADA) ---

            // 1. Etiqueta de instrucción (Texto largo)
            Label lblInstruccion = new Label();
            lblInstruccion.Text = "Ingresa ID o Doble Clic en Inventario:";
            lblInstruccion.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lblInstruccion.Location = new Point(20, 50);
            lblInstruccion.AutoSize = true;
            this.Controls.Add(lblInstruccion);

            // 2. Caja de Texto (Movida a la derecha para no chocar)
            // Calculamos: El texto anterior ocupa unos 280 pixeles. Ponemos esto en 310.
            txtIdVenta = new TextBox();
            txtIdVenta.Location = new Point(310, 48);
            txtIdVenta.Size = new Size(80, 30);
            txtIdVenta.Font = new Font("Segoe UI", 10);
            this.Controls.Add(txtIdVenta);

            // 3. Botón (Movido a la derecha de la caja de texto)
            btnVender = new Button();
            btnVender.Text = "VENDER ID";
            btnVender.Location = new Point(410, 45); // X=410 le da aire
            btnVender.Size = new Size(120, 32); // Botón un poco más grande
            btnVender.BackColor = Color.LightGreen;
            btnVender.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnVender.Cursor = Cursors.Hand; // Manita al pasar el mouse
            btnVender.Click += AccionBotonVender;
            this.Controls.Add(btnVender);

            // --- TABLAS Y GRÁFICOS ---

            // Título Inventario
            Label lblInv = new Label();
            lblInv.Text = "1. INVENTARIO (Productos Disponibles)";
            lblInv.Location = new Point(20, 90);
            lblInv.AutoSize = true;
            lblInv.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.Controls.Add(lblInv);

            // Tabla Inventario
            gridInventario = new DataGridView();
            gridInventario.Location = new Point(20, 115);
            gridInventario.Size = new Size(420, 500);
            gridInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridInventario.ReadOnly = true;
            gridInventario.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridInventario.BackgroundColor = Color.White; // Fondo blanco más limpio
            // Evento doble clic
            gridInventario.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    var producto = gridInventario.Rows[e.RowIndex].DataBoundItem as ProductoInventario;
                    if (producto != null) RegistrarVenta(producto);
                }
            };
            this.Controls.Add(gridInventario);

            // Título Ventas
            Label lblRep = new Label();
            lblRep.Text = "2. REPORTE DE VENTAS (Historial)";
            lblRep.Location = new Point(460, 90);
            lblRep.AutoSize = true;
            lblRep.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.Controls.Add(lblRep);

            // Tabla Ventas
            gridVentas = new DataGridView();
            gridVentas.Location = new Point(460, 115);
            gridVentas.Size = new Size(420, 500);
            gridVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridVentas.ReadOnly = true;
            gridVentas.BackgroundColor = Color.WhiteSmoke;
            this.Controls.Add(gridVentas);

            // Gráfico
            graficoReporte = new Chart();
            graficoReporte.Location = new Point(900, 115);
            graficoReporte.Size = new Size(420, 500);

            ChartArea area = new ChartArea();
            graficoReporte.ChartAreas.Add(area);
            Legend leyenda = new Legend();
            leyenda.Docking = Docking.Bottom;
            graficoReporte.Legends.Add(leyenda);
            graficoReporte.Titles.Add("Ventas Totales (%)");
            this.Controls.Add(graficoReporte);

            // Botón Info
            Button btnInfo = new Button();
            btnInfo.Text = "Ver Teoría (A, B, C)";
            btnInfo.Location = new Point(20, 630);
            btnInfo.Size = new Size(150, 40);
            btnInfo.Click += (s, e) => MessageBox.Show("A. Tabular: Inventario y Ventas detalladas.\nB. Gráfica: Pastel con %.\nC. Jerarquía: Colores en tabla de ventas.");
            this.Controls.Add(btnInfo);
        }

        private Button btnVender; // Variable declarada aquí para uso interno

        // --- LÓGICA ---
        private void AccionBotonVender(object sender, EventArgs e)
        {
            if (int.TryParse(txtIdVenta.Text, out int idIngresado))
            {
                var producto = catalogo.FirstOrDefault(p => p.Id == idIngresado);
                if (producto != null)
                {
                    RegistrarVenta(producto);
                    txtIdVenta.Clear();
                    txtIdVenta.Focus();
                }
                else MessageBox.Show("ID no encontrado en inventario.");
            }
        }

        private void RegistrarVenta(ProductoInventario p)
        {
            Venta v = new Venta { IdProducto = p.Id, Producto = p.Nombre, Categoria = p.Categoria, Monto = p.Precio };
            listaVentasRealizadas.Add(v);
            ActualizarReportes();
        }

        private void ActualizarReportes()
        {
            // Inventario
            gridInventario.DataSource = null;
            gridInventario.DataSource = catalogo;
            if (gridInventario.Columns["Precio"] != null)
                gridInventario.Columns["Precio"].DefaultCellStyle.Format = "C2";

            // Ventas
            gridVentas.DataSource = null;
            gridVentas.DataSource = listaVentasRealizadas;
            if (gridVentas.Columns["Monto"] != null)
                gridVentas.Columns["Monto"].DefaultCellStyle.Format = "C2";

            // Gráfico
            graficoReporte.Series.Clear();
            Series serie = new Series("Ventas");
            serie.ChartType = SeriesChartType.Pie;
            serie.Label = "#PERCENT";
            serie.LegendText = "#VALX";

            var datos = listaVentasRealizadas
                .GroupBy(v => v.Categoria)
                .Select(g => new { Categoria = g.Key, Total = g.Sum(v => v.Monto) })
                .ToList();

            foreach (var item in datos) serie.Points.AddXY(item.Categoria, item.Total);
            graficoReporte.Series.Add(serie);

            AplicarColores();
        }

        private void AplicarColores()
        {
            gridVentas.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewRow fila in gridVentas.Rows)
                {
                    var venta = fila.DataBoundItem as Venta;
                    if (venta != null)
                    {
                        if (venta.Monto > 1000)
                        {
                            fila.DefaultCellStyle.BackColor = Color.LightGreen;
                            fila.DefaultCellStyle.Font = new Font(gridVentas.Font, FontStyle.Bold);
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