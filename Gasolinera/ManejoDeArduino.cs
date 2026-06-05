using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gasolinera
{
    public class ManejoDeArduino
    {
        public static SerialPort Puerto;

        public static void Conectar()
        {
            try
            {
                Puerto = new SerialPort("COM5", 9600);
                Puerto.Open();
            }
            catch (Exception ex) 
            {
                throw new Exception("No se pudo conectar con Arduino: " + ex.Message);
            }
        }

        public static void Enviar(string comando)
        {
            if (Puerto != null && Puerto.IsOpen)
            {
                Puerto.WriteLine(comando);
            }
        }

        public static void Descoenctar()
        {
            if (Puerto != null && Puerto.IsOpen)
            {
                Puerto.Close();
            }
        }
    }
}
