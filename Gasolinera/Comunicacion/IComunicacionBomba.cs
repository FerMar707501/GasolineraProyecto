namespace Gasolinera.Comunicacion
{
    // Interfaz que define el contrato de comunicación con el hardware de las bombas.
    // Cuando se incorpore el circuito Arduino, se implementará esta interfaz
    // con comunicación USB/Serial real sin necesidad de cambiar el resto del código.
    public interface IComunicacionBomba
    {
        // Envía una orden de inicio de abastecimiento al microcontrolador
        bool EnviarOrdenInicio(int numeroBomba, double litrosSolicitados);

        // Envía una orden de detención al microcontrolador
        bool EnviarOrdenDetener(int numeroBomba);

        // Recibe la respuesta del microcontrolador (litros realmente servidos)
        double RecibirLitrosServidos(int numeroBomba);

        // Indica si hay comunicación activa con el hardware
        bool EstaConectado();
    }
}
