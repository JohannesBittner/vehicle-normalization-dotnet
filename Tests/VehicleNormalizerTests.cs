using Web.Normalization;

namespace Tests;

public class VehicleNormalizerTests
{
    [Theory]
    [InlineData("vw", "Volkswagen")]
    [InlineData("Volkswagen AG", "Volkswagen")]
    [InlineData("Harley-Davidson, Inc.", "Harley-Davidson")]
    [InlineData("toyota", "Toyota")]
    [InlineData("toyota motor corp", "Toyota Motor")]
    public void Marke_wird_vereinheitlicht(string raw, string expected) =>
        Assert.Equal(expected, VehicleNormalizer.NormalizeBrand(raw));

    [Theory]
    [InlineData("a3", "A3")]
    [InlineData("3ER", "3er")]
    [InlineData("golf   viii gti", "Golf VIII GTI")]
    [InlineData("civic", "Civic")]
    public void Modell_wird_vereinheitlicht(string raw, string expected) =>
        Assert.Equal(expected, VehicleNormalizer.NormalizeModel(raw));

    [Theory]
    [InlineData(" wvwzzz1kzaw000001 ", true)]
    [InlineData("WVWZZZ1KZAW00000O", false)]
    [InlineData("ZUKURZ", false)]
    public void Vin_Format_wird_geprüft(string vin, bool expected)
    {
        var result = new VehicleNormalizer().Normalize(new VehicleInput { Vin = vin });

        Assert.Equal(expected, result.VinValid);
    }

    [Theory]
    [InlineData(VehicleType.Car, false)]
    [InlineData(VehicleType.Motorcycle, true)]
    public void Hubraum_hängt_vom_Fahrzeugtyp_ab(VehicleType type, bool expected)
    {
        var result = new VehicleNormalizer().Normalize(
            new VehicleInput { VehicleType = type, DisplacementCcm = 125 });

        Assert.Equal(expected, result.DisplacementPlausible);
    }
}