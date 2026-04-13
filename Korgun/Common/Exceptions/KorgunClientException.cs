using System;
using System.Collections.Generic;
using System.Text;

namespace Korgun.Common.Exceptions
{
    public class KorgunClientException : Exception
    {
        public KorgunClientException() : base()
        {
        }

        public KorgunClientException(string message) : base(message)
        {
        }

        public KorgunClientException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
