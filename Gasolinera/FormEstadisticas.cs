using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Gasolinera.Models;

namespace Gasolinera
{
    public partial class FormEstadisticas : Form
    {
        private readonly GestorBombas _gestor;

        // Constructor sin parámetros requerido por el diseñador de Visual Studio
        public FormEstadisticas() { InitializeComponent(); }

        public FormEstadisticas(GestorBombas gestor)
        {
            _gestor = gestor;
            InitializeComponent();
        }

        // ── Carga inicial ─────────────────────────────────────────────────────

        private void FormEstadisticas_Load(object sender, EventArgs e)
        {
            ConfigurarColumnasCierre();
            ConfigurarColumnasPrepago();
            ConfigurarColumnasTanque();
            ConfigurarColumnasBombas();

            CargarPrepago();
            CargarTanqueLleno();
            CargarEstadisticasBombas();
        }

        // ── Configuración de columnas ─────────────────────────────────────────

        private void ConfigurarColumnasCierre()
        {
            dgvCierre.Columns.Add(new DataGridViewTextBoxColumn { Name = "Fecha",    HeaderText = "Fecha y Hora",      FillWeight = 18 });
            dgvCierre.Columns.Add(new DataGridViewTextBoxColumn { Name = "Bomba",    HeaderText = "Bomba",             FillWeight = 7  });
            dgvCierre.Columns.Add(new DataGridViewTextBoxColumn { Name = "Cliente",  HeaderText = "Cliente",           FillWeight = 20 });
            dgvCierre.Columns.Add(new DataGridViewTextBoxColumn { Name = "Nit",      HeaderText = "NIT / CF",          FillWeight = 13 });
            dgvCierre.Columns.Add(new DataGridViewTextBoxColumn { Name = "Tipo",     HeaderText = "Tipo",              FillWeight = 14 });
            dgvCierre.Columns.Add(new DataGridViewTextBoxColumn { Name = "Litros",   HeaderText = "Litros",            FillWeight = 12 });
            dgvCierre.Columns.Add(new DataGridViewTextBoxColumn { Name = "Monto",    HeaderText = "Monto (Q)",         FillWeight = 16 });
        }

        private void ConfigurarColumnasPrepago()
        {
            dgvPrepago.Columns.Add(new DataGridViewTextBoxColumn { Name = "Fecha",    HeaderText = "Fecha y Hora",     FillWeight = 18 });
            dgvPrepago.Columns.Add(new DataGridViewTextBoxColumn { Name = "Bomba",    HeaderText = "Bomba",            FillWeight = 7  });
            dgvPrepago.Columns.Add(new DataGridViewTextBoxColumn { Name = "Cliente",  HeaderText = "Cliente",          FillWeight = 22 });
            dgvPrepago.Columns.Add(new DataGridViewTextBoxColumn { Name = "Nit",      HeaderText = "NIT / CF",         FillWeight = 13 });
            dgvPrepago.Columns.Add(new DataGridViewTextBoxColumn { Name = "Pagado",   HeaderText = "Monto Pagado (Q)", FillWeight = 15 });
            dgvPrepago.Columns.Add(new DataGridViewTextBoxColumn { Name = "Solicit",  HeaderText = "Litros Solicit.",  FillWeight = 13 });
            dgvPrepago.Columns.Add(new DataGridViewTextBoxColumn { Name = "Servidos", HeaderText = "Litros Servidos",  FillWeight = 12 });
        }

        private void ConfigurarColumnasTanque()
        {
            dgvTanque.Columns.Add(new DataGridViewTextBoxColumn { Name = "Fecha",   HeaderText = "Fecha y Hora",  FillWeight = 20 });
            dgvTanque.Columns.Add(new DataGridViewTextBoxColumn { Name = "Bomba",   HeaderText = "Bomba",         FillWeight = 8  });
            dgvTanque.Columns.Add(new DataGridViewTextBoxColumn { Name = "Cliente", HeaderText = "Cliente",       FillWeight = 24 });
            dgvTanque.Columns.Add(new DataGridViewTextBoxColumn { Name = "Nit",     HeaderText = "NIT / CF",      FillWeight = 14 });
            dgvTanque.Columns.Add(new DataGridViewTextBoxColumn { Name = "Litros",  HeaderText = "Litros Servidos", FillWeight = 16 });
            dgvTanque.Columns.Add(new DataGridViewTextBoxColumn { Name = "Monto",   HeaderText = "Monto Total (Q)", FillWeight = 18 });
        }

        private void ConfigurarColumnasBombas()
        {
            dgvBombas.Columns.Add(new DataGridViewTextBoxColumn { Name = "Bomba",   HeaderText = "Bomba",                   FillWeight = 12 });
            dgvBombas.Columns.Add(new DataGridViewTextBoxColumn { Name = "Estado",  HeaderText = "Estado",                  FillWeight = 16 });
            dgvBombas.Columns.Add(new DataGridViewTextBoxColumn { Name = "Total",   HeaderText = "Total Abastecimientos",   FillWeight = 22 });
            dgvBombas.Columns.Add(new DataGridViewTextBoxColumn { Name = "Litros",  HeaderText = "Litros Totales",          FillWeight = 18 });
            dgvBombas.Columns.Add(new DataGridViewTextBoxColumn { Name = "Monto",   HeaderText = "Monto Total (Q)",         FillWeight = 20 });
            dgvBombas.Columns.Add(new DataGridViewTextBoxColumn { Name = "Tipo",    HeaderText = "Tipo Más Frecuente",      FillWeight = 22 });
        }

        // ── Botón Consultar (Tab Cierre de Caja) ──────────────────────────────

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            CargarCierreDeCaja(dtpFecha.Value.Date);
        }

        // ── Carga de datos ────────────────────────────────────────────────────

        private void CargarCierreDeCaja(DateTime fecha)
        {
            dgvCierre.Rows.Clear();

            List<Abastecimiento> lista = _gestor.ObtenerAbastecimientosPorFecha(fecha);

            foreach (Abastecimiento a in lista)
            {
                dgvCierre.Rows.Add(
                    a.FechaHora.ToString("dd/MM/yyyy HH:mm"),
                    "Bomba " + a.NumeroBomba,
                    a.NombreCliente,
                    string.IsNullOrWhiteSpace(a.NitCliente) ? "CF" : a.NitCliente,
                    DescripcionTipo(a.Tipo),
                    a.LitrosServidos.ToString("F2"),
                    a.MontoFinal.ToString("F2")
                );
            }

            AplicarColorFilas(dgvCierre, 5, "Prepago", Color.FromArgb(255, 250, 220));

            double totalQ      = lista.Sum(a => a.MontoFinal);
            double totalLitros = lista.Sum(a => a.LitrosServidos);
            lblResumenCierre.Text = string.Format(
                "Fecha: {0}   |   Abastecimientos: {1}   |   Total litros: {2:F2} L   |   Total recaudado: Q {3:F2}",
                fecha.ToString("dd/MM/yyyy"), lista.Count, totalLitros, totalQ);
        }

        private void CargarPrepago()
        {
            dgvPrepago.Rows.Clear();

            List<Abastecimiento> lista = _gestor.ObtenerAbastecimientosPorTipo(TipoAbastecimiento.Prepago)
                .Where(a => a.Completado).OrderByDescending(a => a.FechaHora).ToList();

            foreach (Abastecimiento a in lista)
            {
                dgvPrepago.Rows.Add(
                    a.FechaHora.ToString("dd/MM/yyyy HH:mm"),
                    "Bomba " + a.NumeroBomba,
                    a.NombreCliente,
                    string.IsNullOrWhiteSpace(a.NitCliente) ? "CF" : a.NitCliente,
                    a.MontoPagado.ToString("F2"),
                    a.LitrosSolicitados.ToString("F4"),
                    a.LitrosServidos.ToString("F2")
                );
            }

            double totalPagado  = lista.Sum(a => a.MontoPagado);
            double totalServidos = lista.Sum(a => a.LitrosServidos);
            lblResumenPrepago.Text = string.Format(
                "Total registros: {0}   |   Litros servidos: {1:F2} L   |   Monto total cobrado: Q {2:F2}",
                lista.Count, totalServidos, totalPagado);
        }

        private void CargarTanqueLleno()
        {
            dgvTanque.Rows.Clear();

            List<Abastecimiento> lista = _gestor.ObtenerAbastecimientosPorTipo(TipoAbastecimiento.TanqueLleno)
                .Where(a => a.Completado).OrderByDescending(a => a.FechaHora).ToList();

            foreach (Abastecimiento a in lista)
            {
                dgvTanque.Rows.Add(
                    a.FechaHora.ToString("dd/MM/yyyy HH:mm"),
                    "Bomba " + a.NumeroBomba,
                    a.NombreCliente,
                    string.IsNullOrWhiteSpace(a.NitCliente) ? "CF" : a.NitCliente,
                    a.LitrosServidos.ToString("F2"),
                    a.MontoFinal.ToString("F2")
                );
            }

            double totalQ      = lista.Sum(a => a.MontoFinal);
            double totalLitros = lista.Sum(a => a.LitrosServidos);
            lblResumenTanque.Text = string.Format(
                "Total registros: {0}   |   Litros servidos: {1:F2} L   |   Monto total cobrado: Q {2:F2}",
                lista.Count, totalLitros, totalQ);
        }

        private void CargarEstadisticasBombas()
        {
            dgvBombas.Rows.Clear();

            List<Bomba>           bombas      = _gestor.ObtenerTodasLasBombas();
            List<Abastecimiento>  todos       = _gestor.ObtenerTodosLosAbastecimientos()
                                                        .Where(a => a.Completado).ToList();
            Bomba masUsada    = _gestor.ObtenerBombaMasUsada();
            Bomba menosUsada  = _gestor.ObtenerBombaMenosUsada();

            foreach (Bomba b in bombas)
            {
                List<Abastecimiento> deBomba = todos.Where(a => a.NumeroBomba == b.Numero).ToList();
                double litros = deBomba.Sum(a => a.LitrosServidos);
                double monto  = deBomba.Sum(a => a.MontoFinal);

                TipoAbastecimiento tipoFrecuente = TipoAbastecimiento.Prepago;
                if (deBomba.Count > 0)
                    tipoFrecuente = deBomba
                        .GroupBy(a => a.Tipo)
                        .OrderByDescending(g => g.Count())
                        .First().Key;

                int rowIdx = dgvBombas.Rows.Add(
                    "Bomba " + b.Numero,
                    b.Estado.ToString(),
                    deBomba.Count,
                    litros.ToString("F2"),
                    monto.ToString("F2"),
                    deBomba.Count > 0 ? DescripcionTipo(tipoFrecuente) : "—"
                );

                // Resaltar la más/menos usada
                if (masUsada != null && b.Numero == masUsada.Numero && deBomba.Count > 0)
                    dgvBombas.Rows[rowIdx].DefaultCellStyle.BackColor = Color.FromArgb(210, 255, 215);
                else if (menosUsada != null && b.Numero == menosUsada.Numero && deBomba.Count == 0)
                    dgvBombas.Rows[rowIdx].DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 200);
            }

            string masNombre   = masUsada   != null ? string.Format("Bomba {0}", masUsada.Numero)   : "—";
            string menosNombre = menosUsada != null ? string.Format("Bomba {0}", menosUsada.Numero) : "—";
            int masCount       = masUsada   != null ? masUsada.TotalAbastecimientos()   : 0;
            int menosCount     = menosUsada != null ? menosUsada.TotalAbastecimientos() : 0;

            lblMasUsada.Text   = string.Format("▲  Bomba más usada:    {0}  ({1} abastecimientos)", masNombre, masCount);
            lblMenosUsada.Text = string.Format("▼  Bomba menos usada:  {0}  ({1} abastecimientos)", menosNombre, menosCount);
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private string DescripcionTipo(TipoAbastecimiento tipo)
        {
            return tipo == TipoAbastecimiento.Prepago ? "Prepago" : "Tanque Lleno";
        }

        private void AplicarColorFilas(DataGridView dgv, int columnaIdx, string valorBuscar, Color color)
        {
            foreach (DataGridViewRow fila in dgv.Rows)
            {
                if (fila.Cells[columnaIdx].Value != null &&
                    fila.Cells[columnaIdx].Value.ToString().Contains(valorBuscar))
                    fila.DefaultCellStyle.BackColor = color;
            }
        }

        // ── Botón Cerrar ──────────────────────────────────────────────────────

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
