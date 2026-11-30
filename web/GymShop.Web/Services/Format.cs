using System.Globalization;

namespace GymShop.Web.Services;

public static class Format
{
    /// <summary>Port of the Next app's eur() (Intl en-IE EUR). Done by hand so it doesn't depend on ICU data being installed.</summary>
    public static string Eur(decimal amount) =>
        (amount < 0 ? "-€" : "€") + Math.Abs(amount).ToString("N2", CultureInfo.InvariantCulture);
}
