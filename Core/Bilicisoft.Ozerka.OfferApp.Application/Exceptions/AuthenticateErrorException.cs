using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Application.Exceptions
{
    public class AuthenticateErrorException : Exception
    {
        public AuthenticateErrorException() : base("Doğrulama başarısız.") { }
        public AuthenticateErrorException(string message) : base(message) { }
        public AuthenticateErrorException(string? message, Exception? innerException) : base(message, innerException) { }
    }
}
