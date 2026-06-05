using System;

namespace Gasolinera.Comunicacion
{
    // Implementación simulada (stub) de IComunicacionBomba.
    // Reemplaza al Arduino mientras no está disponible el circuito físico.
    // Cuando el circuito esté listo, se crea ComunicacionArduino : IComunicacionBomba
    // y se usa en su lugar sin tocar el resto del proyecto.
    public class ComunicacionSimulada : IComunicacionBomba
    {
        private double _litrosSolicitadosSimulados;

        public bool EnviarOrdenInicio(int numeroBomba, double litrosSolicitados)
        {
            _litrosSolicitadosSimulados = litrosSolicitados;
            return true;
        }

        public bool EnviarOrdenDetener(int numeroBomba)
        {
            return true;
        }

        // Simula que se sirvió exactamente lo solicitado
        public double RecibirLitrosServidos(int numeroBomba)
        {
            return _litrosSolicitadosSimulados;
        }

        public bool EstaConectado()
        {
            // En modo simulado siempre reporta conexión activa
            return true;
        }
    }
}
