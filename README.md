# Fahrzeug-Normalisierung (.NET)

Kleine Demo-Anwendung, die Fahrzeugdaten von PKW und Motorrädern vereinheitlicht und prüft. C#-Umsetzung meiner [Python-API](https://github.com/JohannesBittner/vehicle-normalization-api-python).

## Funktionen

- Marken und Modelle vereinheitlichen (z. B. `vw` zu `Volkswagen`, `golf viii gti` zu `Golf VIII GTI`)
- VIN-Format prüfen (17 Zeichen ohne I, O, Q, keine Prüfziffer)
- Hubraum und Leistung auf Plausibilität prüfen
- Ergebnisse ohne Duplikate im Verlauf speichern, mit Hinweis bei fraglichem Fahrzeugtyp
- REST-Endpunkt zur Normalisierung

## Technik

.NET 10, Blazor Server, ASP.NET Core, EF Core mit SQLite, Bootstrap, xUnit, GitHub Actions

## Starten

Voraussetzung ist das .NET 10 SDK.

```bash
dotnet run --project Web
```
Die Adresse steht in der Konsole. Die Datenbank wird beim Start automatisch angelegt.

### Verlaufs leeren 

App beenden, dann:

```bash
rm Web/history.db*
```

Die Adresse steht in der Konsole. Die Datenbank wird beim Start automatisch angelegt.

## API

`POST /api/v1/normalize` (speichert nichts im Verlauf)

```bash
curl -X POST http://localhost:5264/api/v1/normalize \
  -H "Content-Type: application/json" \
  -d '{"vehicleType":"car","brand":"vw","model":"golf gti","vin":"wvwzzz1kzaw000001","displacementCcm":1984,"powerKw":180}'
```

Fehlende Pflichtfelder führen zu `400`. Ein falsches VIN-Format oder unplausible Werte werden im Ergebnis nur markiert.

## Frontend (Blazor)

### Normalisierung
- Eingabeformular für die Fahrzeugdaten (manuelle Eingabe oder Beispiele aus dem Dropdown-Menü)
- Direkte Anzeige der normalisierten Werte sowie Warn-Badges bei fehlerhaftem VIN-Format oder unplausiblen Angaben
- Ergebnisse lassen sich in den Verlauf übernehmen – inklusive Duplikatsprüfung

![Screenshot der Normalisierungs-Ansicht](Docs/frontend_Normalisierung.png)

### Verlauf
- Tabellarische Übersicht der zuletzt gespeicherten Normalisierungen (ohne Duplikate)
- Enthält Zeitstempel, Fahrzeugtyp, Marke, Modell, VIN, Hubraum und Leistung inklusive Status-Hinweisen

![Screenshot der Verlaufs-Ansicht](Docs/frontend_Verlauf.png)

## Tests

```bash
dotnet test
```

Unit-Tests für die Fachlogik und Integrationstests für die API.

## Aufbau

| Ordner | Inhalt |
| --- | --- |
| `Web/Normalization` | Fachlogik, unabhängig von der Oberfläche |
| `Web/Components` | Blazor-Seiten und Layout |
| `Web/Data`, `Web/Migrations` | EF Core |
| `Tests` | xUnit-Tests |