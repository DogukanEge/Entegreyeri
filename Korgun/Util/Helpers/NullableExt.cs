using System;

namespace Korgun.Util.Helpers
{
    internal static class NullableExt
    {
        public static T? GetValueOrNull<T>(this string valueAsString)
            where T : struct
        {
            if (string.IsNullOrEmpty(valueAsString))
                return null;
            return (T)Convert.ChangeType(valueAsString, typeof(T));
        }

        public static T? GetValueOrDefault<T>(this string valueAsString)
            where T : struct
        {
            if (string.IsNullOrEmpty(valueAsString))
                return default(T);
            return (T)Convert.ChangeType(valueAsString, typeof(T));
        }

    }
}