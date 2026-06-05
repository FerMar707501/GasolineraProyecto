using System.Collections.Generic;

namespace Gasolinera.Datos
{
    // DTO raíz que representa el archivo JSON completo de la gasolinera.
    // Contiene el estado global persistente entre sesiones.
    public class DatosArchivoDTO
    {
        public double PrecioLitro                    { get; set; }
        public int ContadorId                        { get; set; }
        public List<AbastecimientoDTO> Abastecimientos { get; set; }

        public DatosArchivoDTO()
        {
            PrecioLitro      = 10.0;
            ContadorId       = 1;
            Abastecimientos  = new List<AbastecimientoDTO>();
        }
    }
}
