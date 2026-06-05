using System;
using System.Collections.Generic;

namespace Gasolinera.Models
{
    public class Bomba
    {
        private int _numero;
        private EstadoBomba _estado;
        private List<Abastecimiento> _historial;
        private Abastecimiento _abastecimientoActual;

        // ── Propiedades ──────────────────────────────────────────────────────
        public int Numero                           { get { return _numero; } }
        public EstadoBomba Estado                   { get { return _estado; } }
        public Abastecimiento AbastecimientoActual  { get { return _abastecimientoActual; } }

        // ── Constructor ──────────────────────────────────────────────────────
        public Bomba(int numero)
        {
            _numero    = numero;
            _estado    = EstadoBomba.Disponible;
            _historial = new List<Abastecimiento>();
        }

        // ── Métodos públicos ─────────────────────────────────────────────────

        public bool EstaDisponible()
        {
            return _estado == EstadoBomba.Disponible;
        }

        public void IniciarAbastecimiento(Abastecimiento abastecimiento)
        {
            if (!EstaDisponible())
                throw new InvalidOperationException(
                    string.Format("La bomba {0} no está disponible en este momento.", _numero));

            _abastecimientoActual = abastecimiento;
            _estado = EstadoBomba.EnUso;
        }

        // Finaliza el abastecimiento y lo mueve al historial
        public void FinalizarAbastecimiento(double litrosServidos)
        {
            if (_abastecimientoActual == null) return;

            _abastecimientoActual.LitrosServidos = litrosServidos;
            _abastecimientoActual.Completado     = true;
            _abastecimientoActual.AjustarPorPrepagoParcial();

            _historial.Add(_abastecimientoActual);
            _abastecimientoActual = null;
            _estado = EstadoBomba.Disponible;
        }

        // Devuelve una copia de solo lectura del historial
        public List<Abastecimiento> ObtenerHistorial()
        {
            return new List<Abastecimiento>(_historial);
        }

        public int TotalAbastecimientos()
        {
            return _historial.Count;
        }

        // Carga un abastecimiento ya completado al historial (usado al iniciar la app)
        public void CargarAbastecimientoHistorico(Abastecimiento abastecimiento)
        {
            if (abastecimiento.Completado && !_historial.Contains(abastecimiento))
                _historial.Add(abastecimiento);
        }

        // ── Método privado de soporte ────────────────────────────────────────
        private string ObtenerEtiquetaEstado()
        {
            switch (_estado)
            {
                case EstadoBomba.Disponible:      return "Disponible";
                case EstadoBomba.EnUso:           return "En uso";
                case EstadoBomba.FueraDeServicio: return "Fuera de servicio";
                default:                          return "Desconocido";
            }
        }

        public override string ToString()
        {
            return string.Format("Bomba {0} — {1}", _numero, ObtenerEtiquetaEstado());
        }
    }
}
