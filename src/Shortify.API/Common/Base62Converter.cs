// Para crear un acortador de URLs eficiente, necesitamos un algoritmo que transforme 
// el Id numérico o autogenerado de la base de datos en una cadena de texto muy corta y única.
// La mejor práctica para esto es usar un algoritmo de Conversión a Base62. 
// La Base62 utiliza los caracteres disponibles más comunes y seguros para URLs: 0-9, a-z, y A-Z (10 + 26 + 26 = 62).
// Con solo 6 caracteres en Base62, puedes obtener más de 56 mil millones de combinaciones únicas (62^6).

using System;
using System.Text;

namespace Shortify.API.Common
{
    public static class Base62Converter
    {
        private const string Alphabet = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

        public static string Encode(long number)
        {
            if (number == 0) return Alphabet[0].ToString();

            var result = new StringBuilder();
            while (number > 0)
            {
                result.Insert(0, Alphabet[(int)(number % 62)]);
                number /= 62;
            }

            return result.ToString();
        }
    }
}