using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tests;

// Startet die App im Speicher und ruft die API wie ein echter Client auf.
public class NormalizeApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private Task<HttpResponseMessage> Post(string brand) =>
        factory.CreateClient().PostAsJsonAsync("/api/v1/normalize", new
        {
            vehicleType = "car", brand, model = "golf gti",
            vin = "wvwzzz1kzaw000001", displacementCcm = 1984, powerKw = 180
        });

    [Fact]
    public async Task Gültige_Anfrage_liefert_normalisierte_Daten()
    {
        var response = await Post("vw");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Volkswagen", json.GetProperty("brand").GetString());
    }

    [Fact]
    public async Task Leere_Marke_liefert_400()
    {
        var response = await Post("");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}