using System.Text.RegularExpressions;

namespace Web.Normalization;

public interface IVehicleNormalizer
{
    VehicleResult Normalize(VehicleInput input);
}

/// <summary>Fachlogik ohne Blazor-Abhängigkeit, damit sie einzeln testbar ist.</summary>
public class VehicleNormalizer : IVehicleNormalizer
{
    private const RegexOptions Options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;

    // Später besser aus einer Stammdatenquelle, für die Demo reicht ein Dictionary.
    private static readonly Dictionary<string, string> BrandAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["vw"] = "Volkswagen", ["volkswagen"] = "Volkswagen",
        ["mercedes"] = "Mercedes-Benz", ["mercedes-benz"] = "Mercedes-Benz", ["mercedes benz"] = "Mercedes-Benz",
        ["bmw"] = "BMW", ["bayerische motoren werke"] = "BMW", ["bmw motorrad"] = "BMW",
        ["audi"] = "Audi", ["skoda"] = "Škoda", ["škoda"] = "Škoda", ["opel"] = "Opel",
        ["harley"] = "Harley-Davidson", ["harley davidson"] = "Harley-Davidson", ["harley-davidson"] = "Harley-Davidson",
        ["ducati"] = "Ducati", ["ktm"] = "KTM", ["kawasaki"] = "Kawasaki", ["yamaha"] = "Yamaha",
        ["honda"] = "Honda", ["suzuki"] = "Suzuki", ["triumph"] = "Triumph",
    };

    private static readonly string[] LegalSuffixes =
    [
        "gmbh & co. kg", "gmbh", "ag", "kg", "se", "co. kg", "ltd.", "ltd", "plc", "inc.", "inc",
        "corp.", "corp", "corporation", "llc", "s.a.", "sa", "s.p.a.", "spa", "n.v.", "b.v.", "group"
    ];

    private static readonly Regex LegalSuffix = new(
        $@"[,\s]+({string.Join("|", LegalSuffixes.Select(Regex.Escape))})\s*$", Options);

    // Römische Ziffern I bis XXXIX, bewusst streng, damit "civic" keine Zahl ist.
    private static readonly Regex RomanNumeral = new(@"^(?:x{0,3})(?:ix|iv|v?i{0,3})\z", Options);

    // BMW-Baureihen wie "3er" behalten das kleine "er".
    private static readonly Regex SeriesEr = new(@"^\d+er\z", Options);

    // Nur Format: 17 Zeichen ohne I, O, Q. Keine Prüfziffer.
    private static readonly Regex VinFormat = new(@"^[A-HJ-NPR-Z0-9]{17}\z");

    private static readonly Dictionary<string, string> ModelOverrides = new(StringComparer.OrdinalIgnoreCase)
    {
        ["gs"] = "GS", ["gt"] = "GT", ["gti"] = "GTI", ["gtd"] = "GTD", ["rs"] = "RS",
        ["xl"] = "XL", ["tdi"] = "TDI", ["tsi"] = "TSI", ["cdi"] = "CDI",
    };

    public VehicleResult Normalize(VehicleInput input)
    {
        var vin = input.Vin.Trim().ToUpperInvariant();
        var isCar = input.VehicleType == VehicleType.Car;

        return new VehicleResult(
            input.VehicleType,
            NormalizeBrand(input.Brand),
            NormalizeModel(input.Model),
            vin,
            VinFormat.IsMatch(vin),
            input.DisplacementCcm,
            isCar ? input.DisplacementCcm is >= 600 and <= 8000 : input.DisplacementCcm is >= 49 and <= 2500,
            input.PowerKw,
            isCar ? input.PowerKw is >= 30 and <= 1000 : input.PowerKw is >= 2 and <= 200);
    }

    public static string NormalizeBrand(string rawBrand)
    {
        var cleaned = rawBrand.Trim();
        string previous;
        do
        {
            previous = cleaned;
            cleaned = LegalSuffix.Replace(cleaned, "");
        } while (cleaned != previous);

        cleaned = cleaned.Trim();
        return BrandAliases.TryGetValue(cleaned, out var brand) ? brand : TitleCase(cleaned);
    }

    public static string NormalizeModel(string rawModel)
    {
        var cleaned = Regex.Replace(rawModel.Trim(), @"\s+", " ");
        if (cleaned.Length <= 3 && !SeriesEr.IsMatch(cleaned))
            return cleaned.ToUpperInvariant();

        return string.Join(' ', cleaned.Split(' ').Select(NormalizeToken));
    }

    private static string NormalizeToken(string token)
    {
        if (ModelOverrides.TryGetValue(token, out var known)) return known;
        if (SeriesEr.IsMatch(token)) return token.ToLowerInvariant();
        if (token.Length > 0 && RomanNumeral.IsMatch(token)) return token.ToUpperInvariant();
        return TitleCase(token);
    }

    // Verhält sich wie str.title() in Python: Erster Buchstabe jedes Wortes groß, Rest klein.
    private static string TitleCase(string value)
    {
        var chars = value.ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            var startsWord = i == 0 || !char.IsLetter(chars[i - 1]);
            chars[i] = startsWord ? char.ToUpperInvariant(chars[i]) : char.ToLowerInvariant(chars[i]);
        }
        return new string(chars);
    }

    public static bool TypeLooksWrong(VehicleType type, int ccm, int kw)
    {
        bool Fits(VehicleType t)
        {
            var r = new VehicleNormalizer().Normalize(
                new VehicleInput { VehicleType = t, DisplacementCcm = ccm, PowerKw = kw });
            return r.DisplacementPlausible && r.PowerPlausible;
        }

        var other = type == VehicleType.Car ? VehicleType.Motorcycle : VehicleType.Car;
        return !Fits(type) && Fits(other);
    }
}