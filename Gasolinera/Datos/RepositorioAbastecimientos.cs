using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Gasolinera.Models;

namespace Gasolinera.Datos
{
    // Maneja la persistencia de todos los datos de la gasolinera en un archivo JSON.
    // Ruta del archivo: carpeta de la aplicación / datos / gasolinera.json
    public class RepositorioAbastecimientos
    {
        private readonly string _rutaArchivo;
        private DatosArchivoDTO _cache;

        // ── Constructor ──────────────────────────────────────────────────────
        public RepositorioAbastecimientos()
        {
            string carpeta = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "datos");

            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            _rutaArchivo = Path.Combine(carpeta, "gasolinera.json");
            _cache = CargarDesdeArchivo();
        }

        // ── Propiedades de estado persistente ────────────────────────────────
        public double PrecioLitro
        {
            get { return _cache.PrecioLitro; }
            set { _cache.PrecioLitro = value; }
        }

        public int ContadorId
        {
            get { return _cache.ContadorId; }
            set { _cache.ContadorId = value; }
        }

        // ── Operaciones CRUD ─────────────────────────────────────────────────

        // Devuelve todos los abastecimientos guardados
        public List<Abastecimiento> ObtenerTodos()
        {
            List<Abastecimiento> resultado = new List<Abastecimiento>();
            foreach (AbastecimientoDTO dto in _cache.Abastecimientos)
                resultado.Add(dto.ToModelo());
            return resultado;
        }

        // Agrega o actualiza un abastecimiento en el archivo
        public void Guardar(Abastecimiento abastecimiento)
        {
            AbastecimientoDTO dto = AbastecimientoDTO.FromModelo(abastecimiento);

            int indice = EncontrarIndice(abastecimiento.Id);
            if (indice >= 0)
                _cache.Abastecimientos[indice] = dto;
            else
                _cache.Abastecimientos.Add(dto);

            GuardarEnArchivo();
        }

        // Guarda el precio del día y el contador de IDs en el archivo
        public void GuardarConfiguracion(double precioLitro, int contadorId)
        {
            _cache.PrecioLitro = precioLitro;
            _cache.ContadorId  = contadorId;
            GuardarEnArchivo();
        }

        // Obtiene el JSON formateado del archivo (útil para mostrar en pantalla)
        public string ObtenerJSON()
        {
            return JsonConvert.SerializeObject(_cache, Formatting.Indented);
        }

        // ── Métodos privados ─────────────────────────────────────────────────

        private DatosArchivoDTO CargarDesdeArchivo()
        {
            try
            {
                if (File.Exists(_rutaArchivo))
                {
                    string json = File.ReadAllText(_rutaArchivo);
                    DatosArchivoDTO datos = JsonConvert.DeserializeObject<DatosArchivoDTO>(json);
                    return datos ?? new DatosArchivoDTO();
                }
            }
            catch (Exception)
            {
                // Si el archivo está corrupto, se empieza desde cero
            }
            return new DatosArchivoDTO();
        }

        private void GuardarEnArchivo()
        {
            string json = JsonConvert.SerializeObject(_cache, Formatting.Indented);
            File.WriteAllText(_rutaArchivo, json);
        }

        private int EncontrarIndice(int id)
        {
            for (int i = 0; i < _cache.Abastecimientos.Count; i++)
            {
                if (_cache.Abastecimientos[i].Id == id)
                    return i;
            }
            return -1;
        }
    }
}
