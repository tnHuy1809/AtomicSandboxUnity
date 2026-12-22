using System;
using System.Globalization;

namespace Automica.Core
{
    /// Quy ước: 1 đơn vị trong lõi mô phỏng = 1 Å.
    public static class UnitFormatter
    {
        public const double FmPerAngstrom = 1e5;

        public static string Length(double angstrom)
        {
            double a = Math.Abs(angstrom);
            var c = CultureInfo.InvariantCulture;
            if (a == 0) return "0 Å";
            if (a < 0.01) return (angstrom * FmPerAngstrom).ToString("0.##", c) + " fm";
            if (a < 10) return angstrom.ToString("0.###", c) + " Å";
            return (angstrom / 10).ToString("0.##", c) + " nm";
        }
    }
}
