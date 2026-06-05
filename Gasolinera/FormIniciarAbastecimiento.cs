using System;
using System.Windows.Forms;
using Gasolinera.Models;

namespace Gasolinera
{
    public partial class FormIniciarAbastecimiento : Form
    {
        private readonly int    _numeroBomba;
        private readonly double _precioLitro;

        // ── Propiedades que lee FormPrincipal al cerrar con OK ────────────────
        public string             NombreCliente    { get; private set; }
        public string             NitCliente       { get; private set; }
        public TipoAbastecimiento TipoSeleccionado { get; private set; }
        public double             MontoPagado      { get; private set; }

        // ── Constructor ───────────────────────────────────────────────────────
        // Constructor sin parámetros requerido por el diseñador de Visual Studio
        public FormIniciarAbastecimiento() { InitializeComponent(); }

        public FormIniciarAbastecimiento(int numeroBomba, double precioLitro)
        {
            InitializeComponent();
            _numeroBomba = numeroBomba;
            _precioLitro = precioLitro;
        }

        // ── Eventos de formulario ─────────────────────────────────────────────

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            lblEncabezado.Text = string.Format("Iniciar Abastecimiento  —  Bomba {0}", _numeroBomba);
            lblPrecioInfo.Text = string.Format("Precio del dia: Q {0:F2} por litro", _precioLitro);
            ActualizarLitrosEquivalentes();
            txtNombre.Focus();
        }

        private void rdbTipo_CheckedChanged(object sender, EventArgs e)
        {
            pnlPrepago.Visible = rdbPrepago.Checked;
        }

        private void chkCF_CheckedChanged(object sender, EventArgs e)
        {
            txtNit.Enabled = !chkCF.Checked;
            if (chkCF.Checked) txtNit.Text = "";
        }

        private void nudMonto_ValueChanged(object sender, EventArgs e)
        {
            ActualizarLitrosEquivalentes();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario()) return;

            NombreCliente    = txtNombre.Text.Trim();
            NitCliente       = chkCF.Checked ? "CF" : txtNit.Text.Trim().ToUpper();
            TipoSeleccionado = rdbPrepago.Checked
                               ? TipoAbastecimiento.Prepago
                               : TipoAbastecimiento.TanqueLleno;
            MontoPagado = rdbPrepago.Checked ? (double)nudMonto.Value : 0;

            double litros = MontoPagado / _precioLitro;
            ManejoDeArduino.Enviar(
                "INICIAR:" +
                _numeroBomba +
                ":" +
                litros.ToString("F2")
            );

            DialogResult = DialogResult.OK;
            Close();
        }

        // ── Métodos privados ──────────────────────────────────────────────────

        private void ActualizarLitrosEquivalentes()
        {
            if (_precioLitro > 0)
            {
                double litros = (double)nudMonto.Value / _precioLitro;
                lblEquivale.Text = string.Format("Equivale a: {0:F2} litros", litros);
            }
        }

        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor ingrese el nombre del cliente.",
                    "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (!chkCF.Checked && string.IsNullOrWhiteSpace(txtNit.Text))
            {
                MessageBox.Show("Ingrese el NIT del cliente o marque la opcion CF.",
                    "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNit.Focus();
                return false;
            }

            if (rdbPrepago.Checked && nudMonto.Value <= 0)
            {
                MessageBox.Show("El monto del prepago debe ser mayor a Q 0.00.",
                    "Monto invalido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudMonto.Focus();
                return false;
            }

            return true;
        }

        private void FormIniciarAbastecimiento_Load(object sender, EventArgs e)
        {

        }
    }
}
