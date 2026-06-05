using System;
using Gasolinera.Models;

namespace Gasolinera.Datos
{
    // DTO (Data Transfer Object) para serializar/deserializar un Abastecimiento en JSON.
    // Tiene propiedades con get y set para que Newtonsoft.Json pueda reconstruirlo.
    public class AbastecimientoDTO
    {
        public int Id                    { get; set; }
        public string NombreCliente      { get; set; }
        public string NitCliente         { get; set; }
        public DateTime FechaHora        { get; set; }
        public TipoAbastecimiento Tipo   { get; set; }
        public int NumeroBomba           { get; set; }
        public double PrecioLitro        { get; set; }
        public double MontoPagado        { get; set; }
        public double LitrosSolicitados  { get; set; }
        public double LitrosServidos     { get; set; }
        public bool Completado           { get; set; }

        // ── Conversión DTO → Modelo (preserva fecha original del archivo) ───
        public Abastecimiento ToModelo()
        {
            return new Abastecimiento(Id, NombreCliente, NitCliente, FechaHora, Tipo,
                                      NumeroBomba, PrecioLitro, MontoPagado,
                                      LitrosSolicitados, LitrosServidos, Completado);
        }

        // ── Conversión Modelo → DTO ──────────────────────────────────────────
        public static AbastecimientoDTO FromModelo(Abastecimiento a)
        {
            return new AbastecimientoDTO
            {
                Id                = a.Id,
                NombreCliente     = a.NombreCliente,
                NitCliente        = a.NitCliente,
                FechaHora         = a.FechaHora,
                Tipo              = a.Tipo,
                NumeroBomba       = a.NumeroBomba,
                PrecioLitro       = a.PrecioLitro,
                MontoPagado       = a.MontoPagado,
                LitrosSolicitados = a.LitrosSolicitados,
                LitrosServidos    = a.LitrosServidos,
                Completado        = a.Completado
            };
        }
    }
}
