using System;
using System.Collections.Generic;
using System.Linq;
using Gasolinera.Datos;

namespace Gasolinera.Models
{
    public class GestorBombas
    {
        private const int TOTAL_BOMBAS = 4;

        private List<Bomba> _bombas;
        private List<Abastecimiento> _todosLosAbastecimientos;
        private int _contadorId;
        private double _precioLitro;
        private readonly RepositorioAbastecimientos _repositorio;

        // ── Propiedades ──────────────────────────────────────────────────────
        public double PrecioLitro
        {
            get { return _precioLitro; }
            set
            {
                _precioLitro = value;
                _repositorio.GuardarConfiguracion(_precioLitro, _contadorId);
            }
        }

        public int TotalAbastecimientos
        {
            get { return _todosLosAbastecimientos.Count; }
        }

        // ── Constructor ──────────────────────────────────────────────────────
        public GestorBombas()
        {
            _bombas                  = new List<Bomba>();
            _repositorio             = new RepositorioAbastecimientos();

            // Restaurar estado persistente desde el archivo
            _precioLitro = _repositorio.PrecioLitro;
            _contadorId  = _repositorio.ContadorId;

            for (int i = 1; i <= TOTAL_BOMBAS; i++)
                _bombas.Add(new Bomba(i));

            // Cargar historial guardado y distribuirlo en las bombas
            _todosLosAbastecimientos = _repositorio.ObtenerTodos();
            CargarHistorialEnBombas();
        }

        // ── Métodos públicos ─────────────────────────────────────────────────

        public Bomba ObtenerBomba(int numero)
        {
            return _bombas.FirstOrDefault(b => b.Numero == numero);
        }

        public List<Bomba> ObtenerTodasLasBombas()
        {
            return new List<Bomba>(_bombas);
        }

        // Crea un nuevo abastecimiento con el ID autoincrementado y lo guarda en disco
        public Abastecimiento CrearAbastecimiento(string nombreCliente,
                                                  string nitCliente,
                                                  TipoAbastecimiento tipo,
                                                  int numeroBomba,
                                                  double montoPagado = 0)
        {
            Abastecimiento a = new Abastecimiento(_contadorId++, nombreCliente, nitCliente,
                                                  tipo, numeroBomba, _precioLitro, montoPagado);
            _repositorio.GuardarConfiguracion(_precioLitro, _contadorId);
            return a;
        }

        // Registra un abastecimiento en la lista en memoria
        public void RegistrarAbastecimiento(Abastecimiento abastecimiento)
        {
            if (!_todosLosAbastecimientos.Contains(abastecimiento))
                _todosLosAbastecimientos.Add(abastecimiento);
        }

        public List<Abastecimiento> ObtenerTodosLosAbastecimientos()
        {
            return new List<Abastecimiento>(_todosLosAbastecimientos);
        }

        // Obtiene el JSON actual del archivo para visualización o depuración
        public string ObtenerJSONActual()
        {
            return _repositorio.ObtenerJSON();
        }

        // ── Estadísticas ─────────────────────────────────────────────────────

        public Bomba ObtenerBombaMasUsada()
        {
            return _bombas.OrderByDescending(b => b.TotalAbastecimientos()).FirstOrDefault();
        }

        public Bomba ObtenerBombaMenosUsada()
        {
            return _bombas.OrderBy(b => b.TotalAbastecimientos()).FirstOrDefault();
        }

        public List<Abastecimiento> ObtenerAbastecimientosPorTipo(TipoAbastecimiento tipo)
        {
            return _todosLosAbastecimientos.Where(a => a.Tipo == tipo).ToList();
        }

        public List<Abastecimiento> ObtenerAbastecimientosPorFecha(DateTime fecha)
        {
            return _todosLosAbastecimientos
                .Where(a => a.Completado && a.FechaHora.Date == fecha.Date)
                .ToList();
        }

        // ── Iniciar / Finalizar abastecimiento ────────────────────────────────

        public bool IniciarAbastecimiento(Abastecimiento abastecimiento)
        {
            if (!BombaExiste(abastecimiento.NumeroBomba)) return false;

            Bomba bomba = ObtenerBomba(abastecimiento.NumeroBomba);
            if (!bomba.EstaDisponible()) return false;

            bomba.IniciarAbastecimiento(abastecimiento);
            RegistrarAbastecimiento(abastecimiento);

            // Persistir el abastecimiento apenas inicia (estado incompleto guardado)
            _repositorio.Guardar(abastecimiento);
            return true;
        }

        public void FinalizarAbastecimiento(int numeroBomba, double litrosServidos)
        {
            Bomba bomba = ObtenerBomba(numeroBomba);
            if (bomba == null) return;

            // Capturar referencia ANTES de llamar a FinalizarAbastecimiento
            // porque ese método pone AbastecimientoActual en null
            Abastecimiento aFinalizado = bomba.AbastecimientoActual;
            bomba.FinalizarAbastecimiento(litrosServidos);

            if (aFinalizado != null)
                _repositorio.Guardar(aFinalizado);
        }

        // ── Métodos privados ──────────────────────────────────────────────────

        private bool BombaExiste(int numero)
        {
            return _bombas.Any(b => b.Numero == numero);
        }

        // Reconstruye el historial de cada bomba al iniciar la aplicación
        private void CargarHistorialEnBombas()
        {
            foreach (Abastecimiento a in _todosLosAbastecimientos)
            {
                Bomba bomba = ObtenerBomba(a.NumeroBomba);
                if (bomba != null && a.Completado)
                    bomba.CargarAbastecimientoHistorico(a);
            }
        }
    }
}

