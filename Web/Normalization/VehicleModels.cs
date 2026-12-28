using System.ComponentModel.DataAnnotations;

namespace Web.Normalization;

public enum VehicleType { Car, Motorcycle }

/// <summary>Eingabe. Entspricht den Pydantic-Request-Modellen der Python-Version.</summary>
public class VehicleInput
{
    public VehicleType VehicleType { get; set; } = VehicleType.Car;

    [Required(ErrorMessage = "Bitte eine Marke eingeben.")]
    public string Brand { get; set; } = "";

    [Required(ErrorMessage = "Bitte ein Modell eingeben.")]
    public string Model { get; set; } = "";

    [Required(ErrorMessage = "Bitte eine VIN eingeben.")]
    public string Vin { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Der Hubraum muss größer als 0 sein.")]
    public int DisplacementCcm { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Die Leistung muss größer als 0 sein.")]
    public int PowerKw { get; set; }
}

public record VehicleResult(
    VehicleType VehicleType,
    string Brand,
    string Model,
    string Vin,
    bool VinValid,
    int DisplacementCcm,
    bool DisplacementPlausible,
    int PowerKw,
    bool PowerPlausible);