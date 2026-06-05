using System;
using System.Windows.Forms;
using Gasolinera.Models;

namespace Gasolinera
{
    public partial class FormFinalizarAbastecimiento : Form
    {
        private readonly Abastecimiento _abastecimiento;
        private readonly double         _precioLitro;

        // Litros confirmados por el operador (valor que regresa al FormPrincipal)
        public double LitrosServidos { get; private set; }

        // ── Constructor ───────────────────────────────────────────────────────
        // Constructor sin parámetros requerido por el diseñador de Visual Studio
        public FormFinalizarAbastecimiento() { InitializeComponent(); }

        public FormFinalizarAbastecimiento(Abastecimiento abastecimiento, double precioLitro)
        {
            InitializeComponent();
            _abastecimiento = abastecimiento;
            _precioLitro    = precioLitro;
        }

        // ── Eventos ───────────────────────────────────────────────────────────

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            CargarDatosAbastecimiento();
            nudLitros.Focus();
        }

        private void nudLitros_ValueChanged(object sender, EventArgs e)
        {
            ActualizarCalculo();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (nudLitros.Value <= 0 && _abastecimiento.Tipo == TipoAbastecimiento.TanqueLleno)
            {
                MessageBox.Show("Debe ingresar los litros dispensados para el tanque lleno.",
                    "Valor requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudLitros.Focus();
                return;
            }

            ManejoDeArduino.Enviar("B" + _abastecimiento.NumeroBomba + "_OFF");
            LitrosServidos = (double)nudLitros.Value;
            DialogResult   = DialogResult.OK;
            Close();
        }

        // ── Métodos privados ──────────────────────────────────────────────────

        private void CargarDatosAbastecimiento()
        {
            lblEncabezado.Text = string.Format(
                "Finalizar Abastecimiento  —  Bomba {0}", _abastecimiento.NumeroBomba);

            lblValCliente.Text = _abastecimiento.NombreCliente;
            lblValNit.Text     = string.IsNullOrEmpty(_abastecimiento.NitCliente)
                                 ? "CF"
                                 : _abastecimiento.NitCliente;
            lblValInicio.Text  = _abastecimiento.FechaHora.ToString("dd/MM/yyyy  HH:mm:ss");

            if (_abastecimiento.Tipo == TipoAbastecimiento.Prepago)
            {
                lblValTipo.Text       = "Prepago";
                lblValTipo.ForeColor  = System.Drawing.Color.DarkOrange;
                lblValSolicitados.Text = string.Format(
                    "{0:F2} litros  (Q {1:F2} prepagados)",
                    _abastecimiento.LitrosSolicitados, _abastecimiento.MontoPagado);

                // Para prepago, el sensor reportaría los litros solicitados
                // El operador puede reducirlo si hubo un corte parcial
                nudLitros.Value   = (decimal)_abastecimiento.LitrosSolicitados;
                nudLitros.Maximum = (decimal)_abastecimiento.LitrosSolicitados;
            }
            else
            {
                lblValTipo.Text        = "Tanque lleno";
                lblValTipo.ForeColor   = System.Drawing.Color.RoyalBlue;
                lblValSolicitados.Text = "Sin limite  (se cobra lo dispensado)";
                nudLitros.Value        = 0m;
                nudLitros.Maximum      = 9999m;
            }

            ActualizarCalculo();
        }

        private void ActualizarCalculo()
        {
            double litros    = (double)nudLitros.Value;
            double totalCobro = Math.Round(litros * _precioLitro, 2);

            lblTotalValor.Text = string.Format("Q {0:F2}", totalCobro);

            // Para prepago: si se sirvió menos de lo solicitado, mostrar reembolso
            if (_abastecimiento.Tipo == TipoAbastecimiento.Prepago)
            {
                double diferencia = Math.Round(_abastecimiento.MontoPagado - totalCobro, 2);
                if (diferencia > 0)
                    lblReembolso.Text = string.Format(
                        "Reembolso al cliente: Q {0:F2}  (pago parcial)", diferencia);
                else
                    lblReembolso.Text = "";
            }
            else
            {
                lblReembolso.Text = "";
            }
        }

        private void FormFinalizarAbastecimiento_Load(object sender, EventArgs e)
        {

        }
    }
}
