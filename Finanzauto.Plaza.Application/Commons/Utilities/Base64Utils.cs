using Finanzauto.Plaza.Application.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finanzauto.Plaza.Application.Commons.Utilities
{
    public static class Base64Utils
    {
        public static string DecodeToString(string base64)
        {
            if (string.IsNullOrWhiteSpace(base64))
                throw new BadRequestException("El Numero de credito no puede ser vacío.");

            string decoded;
            try
            {
                var bytes = Convert.FromBase64String(base64);
                decoded = Encoding.UTF8.GetString(bytes);
            }
            catch (FormatException)
            {
                throw new BadRequestException("No es posible guardar su respuesta. url no valida.");
            }

            return decoded;
        }
    }
}
