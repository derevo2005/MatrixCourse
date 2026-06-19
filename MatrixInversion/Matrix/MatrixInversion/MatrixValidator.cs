using System.Globalization;

namespace MatrixInversion
{
    public static class MatrixValidator
    {
        public static bool TryParse(string? rawValue, out double result)
        {
            result = 0;

            if (string.IsNullOrWhiteSpace(rawValue))
                return false;

            string normalized = rawValue.Replace(',', '.');

            return double.TryParse(
                normalized,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out result);
        }
    }
}
