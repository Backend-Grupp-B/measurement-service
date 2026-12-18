# Measurement Service API

## 1. Projektbeskrivning

Measurement Service API är ett REST API utvecklat i ASP.NET Core och C#. Projektets syfte är att ta emot, lagra och tillhandahålla sensormätningar för temperatur och luftfuktighet.

API:t fungerar som en mellanhand mellan relay-applikationen och dashboarden. Relay-applikationen skickar in mätvärden till API:t, som sedan gör informationen tillgänglig för dashboarden.

Projektet är utvecklat som en del av kursen Backend vid Nackademin.

Gruppen har använt Azure DevOps för att planera, organisera och följa upp projektets utvecklingsarbete. Vi har arbetat med Boards för att skapa och fördela User Stories, Tasks och Features samt planera arbetet i Sprints. Azure DevOps har även använts för att följa projektets framsteg och hålla koll på arbetsuppgifter och ansvarsfördelning.

## 2. Systemarkitektur

Systemets dataflöde:

```text
Datakälla / Sensor
        |
        v
    MQTT Broker
        |
        v
Relay-applikation
        |
        | HTTP POST
        v
Measurement Service API
        |
        | HTTP GET
        v
    Dashboard
```

### Komponenter

- **Datakälla:** Producerar sensorvärden.
- **MQTT Broker:** Hanterar kommunikation mellan datakällor och relay-applikationen.
- **Relay-applikation:** Tar emot sensordata och skickar mätningar vidare till API:t.
- **Measurement Service API:** Tar emot, validerar och lagrar mätningar samt tillhandahåller data via HTTP-endpoints.
- **Dashboard:** Hämtar och presenterar mätdata för användaren.

## 3. Funktionalitet

API:t stödjer följande mätområden:

| Mätområde | Typ | Plats | Enhet |
|---|---|---|---|
| Innetemperatur | temperature | inside | °C |
| Luftfuktighet | humidity | inside | % |
| Utetemperatur | temperature | outside | °C |

API:t erbjuder funktionalitet för att:

- Ta emot nya mätningar via HTTP POST.
- Validera inkommande mätdata.
- Lagra mätningar i minnet.
- Hämta samtliga sparade mätningar.
- Hämta den senaste mätningen.
- Undvika att spara en ny luftfuktighetsmätning om värdet är oförändrat, enligt projektets nuvarande logik.

## 4. Teknikstack

- C#
- ASP.NET Core
- .NET [11]
- REST API
- HTTP / HTTPS
- JSON
- MQTT
- Dashboard - Html, CSS, JScript
- Relay-applikation - C#, .NET

## 5. Projektstruktur

Projektet är uppdelat i moduler och lager för att separera ansvar och underlätta utveckling och testning.

```text
MeasurementService/
├── Modules/
│   ├── InsideHumidityModule/
│   │   ├── Endpoints/
│   │   ├── Models/
│   │   ├── Repositories/
│   │   └── Services/
│   │
│   ├── InsideTemperatureModule/
│   │   ├── Endpoints/
│   │   ├── Models/
│   │   ├── Repositories/
│   │   └── Services/
│   │
│   └── OutsideTemperatureModule/
│       ├── Endpoints/
│       ├── Models/
│       ├── Repositories/
│       └── Services/
│
└── MeasurementService.api/
    └── Program.cs
```

Exempel på modulstruktur:

```text
InsideHumidityModule/
├── Endpoints/
│   └── InsideHumidityEndpoints.cs
│
├── Models/
│   ├── CreateHumidityResult.cs
│   ├── CreateInsideHumidityDto.cs
│   ├── InsideHumidityModel.cs
│   └── ResultStatusHTTP.cs
│
├── Repositories/
│   ├── IHumidityRepository.cs
│   └── InsideHumidityRepository.cs
│
└── Services/
    ├── IHumidityService.cs
    └── InsideHumidityService.cs
```

### Lager och ansvar

- **Endpoints:** Hanterar HTTP-anrop och returnerar HTTP-svar.
- **DTO:** Representerar inkommande data och används för validering.
- **Model:** Representerar en mätning i applikationen.
- **Service:** Hanterar applikationens logik och samordnar operationer.
- **Repository:** Ansvarar för lagring och hämtning av mätningar.
- **Result:** Representerar resultatet av en operation mellan applikationens lager.

## 6. API Endpoints

### Luftfuktighet inomhus

| HTTP-metod | Endpoint | Beskrivning |
|---|---|---|
| POST | `/api/measurements/inside/humidity` | Tar emot och sparar en luftfuktighetsmätning |
| GET | `/api/measurements/inside/humidity` | Hämtar samtliga sparade mätningar |
| GET | `/api/measurements/inside/humidity/latest` | Hämtar den senaste mätningen |

Motsvarande endpoints finns för innetemperatur och utetemperatur.

### Exempel på inkommande JSON

```json
{
  "deviceId": "humidity-inside-01",
  "type": "humidity",
  "location": "inside",
  "value": 45.5,
  "unit": "%",
  "timestamp": "2026-12-17T10:15:00+01:00"
}
```

### Validering

Inkommande mätningar kontrolleras bland annat utifrån:

- DeviceId måste vara angivet.
- Type måste motsvara mätområdet.
- Location måste motsvara mätningens placering.
- Value måste ligga inom tillåtet intervall.
- Unit måste vara korrekt.
- Timestamp måste vara giltig.

För luftfuktighet är det tillåtna värdeintervallet 0–100 procent.

### HTTP-statuskoder

| Statuskod | Betydelse |
|---|---|
| 200 OK | Anropet lyckades |
| 201 Created | En ny mätning har skapats |
| 400 Bad Request | Inkommande data är ogiltig |
| 404 Not Found | Ingen mätning kunde hittas |
| 409 Conflict | Konflikt med befintlig data, om tillämpligt |
| 500 Internal Server Error | Ett oväntat serverfel har inträffat |

## 7. Installation och uppstart

### Förutsättningar

- [Visual Studio / Visual Studio Code]
- .NET SDK [version]
- Git
- [Eventuella ytterligare beroenden]

### Hämta projektet

```bash
git clone [repository-url]
cd [project-directory]
```

### Starta API:t

Öppna lösningen i Visual Studio och starta API-projektet.

Alternativt via terminal:

```bash
dotnet restore
dotnet build
dotnet run --project [API-project-path]
```

API:ts adress och port anges i projektets konfiguration.

### Starta övriga komponenter

1. Starta MQTT Broker.
2. Starta relay-applikationen.
3. Starta API:t.
4. Starta dashboarden.
5. Kontrollera att mätdata skickas och hämtas korrekt.

## 8. Testning

Projektet testas för att verifiera att API:t fungerar enligt krav och förväntat beteende.

Testningen omfattar exempelvis:

- Giltiga mätningar kan skickas och sparas.
- Ogiltiga mätvärden avvisas.
- Felaktig typ, plats eller enhet avvisas.
- GET-anrop returnerar sparad data.
- GET latest returnerar den senaste mätningen.
- API:t hanterar tom lagring korrekt.
- Relay-applikationen kan skicka data till API:t.
- Dashboarden kan hämta och presentera data.

### Testverktyg

- [Postman / annat API-testverktyg]
- [Eventuella automatiserade testverktyg]

## 9. Lagring

Projektets nuvarande lagringslösning använder in-memory storage.

Mätningar lagras i applikationens minne och finns tillgängliga så länge API-processen körs.

**Observera:** Data försvinner när API:t startas om. Ingen permanent databas används i den nuvarande implementationen.

## 10. Felsökning

| Problem | Möjlig orsak |
|---|---|
| API:t kan inte nås | API:t är inte startat eller fel adress/port används |
| GET returnerar 404 | Ingen mätning finns sparad eller endpointen är felaktig |
| POST returnerar 400 | Inkommande data uppfyller inte valideringskraven |
| Dashboard visar inga värden | API-anropet misslyckas, data saknas eller dashboarden hanterar svaret fel |
| Dashboard visar API ej tillgängligt | Statuskontrollen kan misslyckas eller API:ts health endpoint saknas/fungerar inte |
| Mätningar försvinner efter omstart | API:t använder in-memory storage |

## 11. Vidareutveckling

Möjliga framtida förbättringar:

- Införa permanent databaslagring.
- Utveckla en separat health endpoint.
- Utöka automatiserad testning.
- Förbättra felhantering och loggning.
- Utöka dashboardens funktionalitet.
- Implementera ytterligare mätområden.

## 12. Användning av AI

Under projektets gång har gruppen använt AI som ett stöd i utvecklingsarbetet. AI har främst använts för att få hjälp med felsökning, förståelse av kod, förslag på lösningar och förbättringar av kodstruktur. Det har även använts som stöd vid dokumentation och formulering av testfall.

All kod och alla förslag har granskats och anpassats av gruppmedlemmarna. AI har fungerat som ett hjälpmedel i arbetet, men gruppen ansvarar själva för projektets implementation och slutresultat.

## 13. Projektmedlemmar

- [Hans Turner/ Inside-Humidity]
- [Isabelle Persson / Outside-Temperature]
- [Selam Araya / Inside-Temperature]
