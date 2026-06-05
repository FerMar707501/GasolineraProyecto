using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Gasolinera.Models;
using Gasolinera.Comunicacion;
using System.IO.Ports;

namespace Gasolinera
{
    public partial class FormPrincipal : Form
    {

        SerialPort puerto;
        private GestorBombas _gestor;
        private IComunicacionBomba _comunicacion;

        // Arreglos paralelos para los controles de cada bomba (índice 0 = bomba 1)
        private GroupBox[] _grpBombas;
        private Label[]    _lblEstados;
        private Label[]    _lblClientes;
        private Label[]    _lblInfos;
        private Button[]   _btnAcciones;

        public FormPrincipal()
        {
            InitializeComponent();
            _gestor       = new GestorBombas();
            _comunicacion = new ComunicacionSimulada();
        }

        // ── Eventos de formulario ─────────────────────────────────────────────

        private void FormPrincipal_Load(object sender, EventArgs e)
        {

            try
            {
                ManejoDeArduino.Conectar();
                MessageBox.Show("Arduino Conectado");
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Error: " + ex.Message);

            }
            CrearPanelesBombas();
            ActualizarUI();
        }

        private void btnActualizarPrecio_Click(object sender, EventArgs e)
        {
            _gestor.PrecioLitro = (double)nudPrecio.Value;
            ActualizarEstatus(string.Format("Precio actualizado a Q {0:F2} por litro.", _gestor.PrecioLitro));
        }

        private void btnEstadisticas_Click(object sender, EventArgs e)
        {
            using (var form = new FormEstadisticas(_gestor))
                form.ShowDialog(this);
        }

        // ── Construcción dinámica de los 4 paneles de bomba ───────────────────

        private void CrearPanelesBombas()
        {
            _grpBombas   = new GroupBox[4];
            _lblEstados  = new Label[4];
            _lblClientes = new Label[4];
            _lblInfos    = new Label[4];
            _btnAcciones = new Button[4];

            // Posiciones en la cuadrícula: (col, fila)
            int[] cols = { 0, 1, 0, 1 };
            int[] filas = { 0, 0, 1, 1 };

            for (int i = 0; i < 4; i++)
            {
                int numBomba = i + 1;

                GroupBox grp = new GroupBox
                {
                    Text      = "",
                    Dock      = DockStyle.Fill,
                    Margin    = new Padding(8),
                    BackColor = Color.White,
                    Font      = new Font("Segoe UI", 9f)
                };

                // Título de la bomba
                Label lblTitulo = new Label
                {
                    Text      = "BOMBA  " + numBomba,
                    Font      = new Font("Segoe UI", 16f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(25, 35, 90),
                    Dock      = DockStyle.Top,
                    Height    = 50,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                // Indicador de estado
                Label lblEstado = new Label
                {
                    Font      = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                    Dock      = DockStyle.Top,
                    Height    = 30,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                // Nombre del cliente en curso
                Label lblCliente = new Label
                {
                    Font      = new Font("Segoe UI", 9.5f, FontStyle.Italic),
                    ForeColor = Color.DimGray,
                    Dock      = DockStyle.Top,
                    Height    = 26,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                // Información del abastecimiento (tipo + litros/monto)
                Label lblInfo = new Label
                {
                    Font      = new Font("Segoe UI", 9f),
                    ForeColor = Color.Gray,
                    Dock      = DockStyle.Top,
                    Height    = 44,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                // Botón de acción
                Button btnAccion = new Button
                {
                    Text      = "Iniciar Abastecimiento",
                    Dock      = DockStyle.Bottom,
                    Height    = 44,
                    Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor    = Cursors.Hand
                };
                btnAccion.FlatAppearance.BorderSize = 0;
                btnAccion.Click += (s, e) => AccionBomba(numBomba);

                // Los controles con DockStyle.Top se agregan en orden inverso
                grp.Controls.Add(btnAccion);
                grp.Controls.Add(lblInfo);
                grp.Controls.Add(lblCliente);
                grp.Controls.Add(lblEstado);
                grp.Controls.Add(lblTitulo);

                _grpBombas[i]   = grp;
                _lblEstados[i]  = lblEstado;
                _lblClientes[i] = lblCliente;
                _lblInfos[i]    = lblInfo;
                _btnAcciones[i] = btnAccion;

                tblBombas.Controls.Add(grp, cols[i], filas[i]);
            }
        }

        // ── Lógica de acción por bomba ────────────────────────────────────────

        private void AccionBomba(int numBomba)
        {
            Bomba bomba = _gestor.ObtenerBomba(numBomba);

            if (bomba.EstaDisponible())
                IniciarAbastecimiento(numBomba);
            else if (bomba.Estado == EstadoBomba.EnUso)
                FinalizarAbastecimiento(numBomba, bomba);
        }

        private void IniciarAbastecimiento(int numBomba)
        {
            using (FormIniciarAbastecimiento frm =
                new FormIniciarAbastecimiento(numBomba, _gestor.PrecioLitro))
            {
                if (frm.ShowDialog() != DialogResult.OK) return;

                Abastecimiento a = _gestor.CrearAbastecimiento(
                    frm.NombreCliente, frm.NitCliente, frm.TipoSeleccionado, numBomba, frm.MontoPagado);

                _gestor.IniciarAbastecimiento(a);
                _comunicacion.EnviarOrdenInicio(numBomba, a.LitrosSolicitados);

                ActualizarUI();
                ActualizarEstatus(string.Format(
                    "Bomba {0} iniciada — Cliente: {1}", numBomba, frm.NombreCliente));
            }
        }

        private void FinalizarAbastecimiento(int numBomba, Bomba bomba)
        {
            Abastecimiento aActual = bomba.AbastecimientoActual;
            if (aActual == null) return;

            using (FormFinalizarAbastecimiento frm =
                new FormFinalizarAbastecimiento(aActual, _gestor.PrecioLitro))
            {
                if (frm.ShowDialog() != DialogResult.OK) return;

                _comunicacion.EnviarOrdenDetener(numBomba);
                _gestor.FinalizarAbastecimiento(numBomba, frm.LitrosServidos);
                ActualizarUI();
                MostrarResumen(aActual);
            }
        }

        private void MostrarResumen(Abastecimiento a)
        {
            string detalleTipo = a.Tipo == TipoAbastecimiento.Prepago
                ? string.Format("Prepago  —  Q {0:F2} pagados", a.MontoPagado)
                : "Tanque lleno";

            string msg = string.Format(
                "Abastecimiento finalizado\r\n\r\n" +
                "Cliente:         {0}\r\n" +
                "NIT:             {1}\r\n" +
                "Bomba:           {2}\r\n" +
                "Tipo:            {3}\r\n" +
                "Litros servidos: {4:F2} L\r\n" +
                "Total cobrado:   Q {5:F2}",
                a.NombreCliente,
                string.IsNullOrEmpty(a.NitCliente) ? "CF" : a.NitCliente,
                a.NumeroBomba,
                detalleTipo, a.LitrosServidos, a.MontoFinal);

            MessageBox.Show(msg, "Abastecimiento Completado",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            ActualizarEstatus(string.Format(
                "Bomba {0} disponible — Q {1:F2} cobrados a {2}",
                a.NumeroBomba, a.MontoFinal, a.NombreCliente));
        }

        // ── Actualización de la interfaz ──────────────────────────────────────

        private void ActualizarUI()
        {
            nudPrecio.Value = (decimal)_gestor.PrecioLitro;
            lblTotal.Text   = _gestor.TotalAbastecimientos.ToString();

            List<Bomba> bombas = _gestor.ObtenerTodasLasBombas();
            for (int i = 0; i < 4; i++)
                ActualizarPanelBomba(i, bombas[i]);
        }

        private void ActualizarPanelBomba(int idx, Bomba bomba)
        {
            switch (bomba.Estado)
            {
                case EstadoBomba.Disponible:
                    _lblEstados[idx].Text      = "  Disponible";
                    _lblEstados[idx].ForeColor = Color.ForestGreen;
                    _lblClientes[idx].Text     = "";
                    _lblInfos[idx].Text        = "";
                    _btnAcciones[idx].Text     = "Iniciar Abastecimiento";
                    _btnAcciones[idx].BackColor = Color.FromArgb(0, 120, 215);
                    _grpBombas[idx].BackColor  = Color.White;
                    _btnAcciones[idx].Enabled  = true;
                    break;

                case EstadoBomba.EnUso:
                    Abastecimiento actual = bomba.AbastecimientoActual;
                    _lblEstados[idx].Text      = "  En uso";
                    _lblEstados[idx].ForeColor = Color.OrangeRed;
                    _lblClientes[idx].Text     = actual != null ? actual.NombreCliente : "";
                    _lblInfos[idx].Text = actual != null
                        ? ObtenerTextoInfo(actual)
                        : "";
                    _btnAcciones[idx].Text     = "Finalizar Abastecimiento";
                    _btnAcciones[idx].BackColor = Color.FromArgb(200, 50, 50);
                    _grpBombas[idx].BackColor  = Color.FromArgb(255, 248, 230);
                    _btnAcciones[idx].Enabled  = true;
                    break;

                case EstadoBomba.FueraDeServicio:
                    _lblEstados[idx].Text      = "  Fuera de servicio";
                    _lblEstados[idx].ForeColor = Color.Gray;
                    _btnAcciones[idx].BackColor = Color.Gray;
                    _btnAcciones[idx].Enabled  = false;
                    _grpBombas[idx].BackColor  = Color.FromArgb(230, 230, 230);
                    break;
            }
        }

        // ── Métodos privados de soporte ───────────────────────────────────────

        private string ObtenerTextoInfo(Abastecimiento a)
        {
            if (a.Tipo == TipoAbastecimiento.Prepago)
                return string.Format("Prepago\r\nQ {0:F2}  →  {1:F2} litros",
                    a.MontoPagado, a.LitrosSolicitados);
            return "Tanque lleno\r\n(sin limite de llenado)";
        }

        private void ActualizarEstatus(string mensaje)
        {
            lblEstatus.Text = mensaje;
        }

        private void tblBombas_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }

    }
}
