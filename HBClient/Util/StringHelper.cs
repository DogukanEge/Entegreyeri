using System;
using System.Collections.Generic;
using System.Text;

namespace HBClient.Util
{
    internal static class StringHelper
    {
        /// <summary>
        /// Adds "Bearer " to the supplied token parameter.
        /// </summary>
        /// <param name="bearerToken">Bearer token</param>
        /// <returns>"Bearer {bearerToken}"</returns>
        internal static string ParseBearerHeader(string bearerToken)
        {
            return $"Bearer {bearerToken}";
        }
    }
}
