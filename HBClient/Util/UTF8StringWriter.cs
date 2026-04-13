using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace HBClient.Util
{
    internal class Utf8StringWriter : StringWriter
    {
        public override Encoding Encoding => Encoding.UTF8;
    }
}
