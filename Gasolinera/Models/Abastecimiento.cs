using System;

namespace Gasolinera.Models
{
    public class Abastecimiento
    {
        private int _id;
        private string _nombreCliente;
        private string _nitCliente;
        private DateTime _fechaHora;
        private TipoAbastecimiento _tipo;
        private int _numeroBomba;
        private double _precioLitro;
        private double _montoPagado;
        private double _litrosSolicitados;
        private double _litrosServidos;
        private bool _completado;

        // ── Propiedades de solo lectura ─────────────────────────────────────
        public int Id                      { get { return _id; } }
        public string NombreCliente        { get { return _nombreCliente; } }
        public string NitCliente           { get { return _nitCliente; } }
        public DateTime FechaHora          { get { return _fechaHora; } }
        public TipoAbastecimiento Tipo     { get { return _tipo; } }
        public int NumeroBomba             { get { return _numeroBomba; } }
        public double PrecioLitro          { get { return _precioLitro; } }
        public double LitrosSolicitados    { get { return _litrosSolicitados; } }

        // ── Propiedades modificables (se actualizan al finalizar) ────────────
        public double MontoPagado
        {
            get { return _montoPagado; }
            set { _montoPagado = value; }
        }

        public double LitrosServidos
        {
            get { return _litrosServidos; }
            set { _litrosServidos = value; }
        }

        public bool Completado
        {
            get { return _completado; }
            set { _completado = value; }
        }

        // Monto real cobrado según litros efectivamente servidos
        public double MontoFinal
        {
            get { return Math.Round(_litrosServidos * _precioLitro, 2); }
        }

        // ── Constructor principal ────────────────────────────────────────────
        public Abastecimiento(int id, string nombreCliente, string nitCliente,
                              TipoAbastecimiento tipo,
                              int numeroBomba, double precioLitro, double montoPagado = 0)
        {
            _id             = id;
            _nombreCliente  = nombreCliente;
            _nitCliente     = nitCliente;
            _fechaHora      = DateTime.Now;
            _tipo           = tipo;
            _numeroBomba    = numeroBomba;
            _precioLitro    = precioLitro;
            _montoPagado    = montoPagado;
            _litrosServidos = 0;
            _completado     = false;

            _litrosSolicitados = (tipo == TipoAbastecimiento.Prepago && precioLitro > 0)
                                 ? Math.Round(montoPagado / precioLitro, 4)
                                 : 0;
        }

        // ── Constructor de reconstrucción desde archivo (preserva fecha original) ─
        internal Abastecimiento(int id, string nombreCliente, string nitCliente,
                                DateTime fechaHora,
                                TipoAbastecimiento tipo, int numeroBomba, double precioLitro,
                                double montoPagado, double litrosSolicitados,
                                double litrosServidos, bool completado)
        {
            _id                = id;
            _nombreCliente     = nombreCliente;
            _nitCliente        = nitCliente;
            _fechaHora         = fechaHora;
            _tipo              = tipo;
            _numeroBomba       = numeroBomba;
            _precioLitro       = precioLitro;
            _montoPagado       = montoPagado;
            _litrosSolicitados = litrosSolicitados;
            _litrosServidos    = litrosServidos;
            _completado        = completado;
        }

        // ── Métodos públicos ─────────────────────────────────────────────────

        // Ajusta el monto pagado si el prepago no se completó
        public void AjustarPorPrepagoParcial()
        {
            if (_tipo == TipoAbastecimiento.Prepago && _litrosServidos < _litrosSolicitados)
                _montoPagado = MontoFinal;
        }

        public override string ToString()
        {
            return string.Format("[#{0}] {1} | Bomba {2} | {3} | {4:dd/MM/yyyy HH:mm}",
                _id, _nombreCliente, _numeroBomba, _tipo, _fechaHora);
        }
    }
}
