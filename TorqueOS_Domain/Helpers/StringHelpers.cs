using System;
using System.Collections.Generic;
using System.Text;

namespace TorqueOS_Domain.Helpers
{
    public static class StringHelpers
    {
        public static string SomenteNumeros(this string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return input;
            return new string([.. input.Where(char.IsDigit)]);
        }

        public static string RemoverCaracteres(this string input, params char[] caracteres)
        {
            if (string.IsNullOrWhiteSpace(input)) return input;
            return new string([.. input.Where(c => !caracteres.Contains(c))]);
        }
    }
}
