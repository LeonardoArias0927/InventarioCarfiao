

namespace Finanzauto.Plaza.Application.Exceptions
{
    public class NotFoundException : ApplicationException
    {
        public NotFoundException(string name, object key) : base($"Entidad \"{name}\" ({key}) no se encontró.")
        {
        }

        public NotFoundException(string message) : base(message)
        {
        }


    }
}
