using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace HBClient.Util
{
    internal static class JsonHelper
    {
        public static byte[] ConvertJsonStringToByteArray(string jsonString, Encoding encoding)
        {
            return encoding.GetBytes(jsonString);
        }

    }
}
