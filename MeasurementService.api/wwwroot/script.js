/*
 * Ange adressen till er ASP.NET Core API här.
 * Exempel: "https://localhost:5000"
 *
 * Använd samma port och protokoll som API:et visar när ni startar projektet.
 * Lämna tom sträng om dashboarden serveras från samma origin som API:et.
 */
const API_BASE_URL = "https://localhost:5000";

const REFRESH_INTERVAL_MS = 60000;

const sensors = [
    {
        key: "inside-temperature",
        name: "Innetemperatur",
        endpoint: "/api/measurements/inside/temperature/latest"
    },
    {
        key: "humidity",
        name: "Luftfuktighet",
        endpoint: "/api/measurements/inside/humidity/latest"
    },
    {
        key: "outside-temperature",
        name: "Utetemperatur",
        endpoint: "/api/measurements/outside/temperature/latest"
    }
];

function element(id) {
    return document.getElementById(id);
}

function formatTimestamp(timestamp) {
    if (!timestamp) return "Tidsstämpel saknas";

    // C# DateTimeOffset kan serialiseras som ISO-format.
    // Normalisera mellanslag mellan datum och tid för webbläsarens datumtolkning.
    const normalized = String(timestamp).replace(
        /^(\d{4}-\d{2}-\d{2}) (\d{2}:\d{2})/,
        "$1T$2"
    );

    const date = new Date(normalized);

    if (Number.isNaN(date.getTime())) {
        return `Mättid: ${timestamp}`;
    }

    return `Mättid: ${date.toLocaleString("sv-SE")}`;
}

function showError(sensor, message) {
    element(`${sensor.key}-value`).textContent = "--";
    element(`${sensor.key}-device`).textContent = "Sensor: --";
    element(`${sensor.key}-time`).textContent = message;

    const status = element(`${sensor.key}-status`);
    status.textContent = "Kunde inte hämta mätning";
    status.className = "card-status error";
}

function showMeasurement(sensor, data) {
    if (!data || typeof data !== "object" || data.value === null || data.value === undefined) {
        showError(sensor, "Ingen mätning registrerad");
        return false;
    }

    element(`${sensor.key}-value`).textContent = data.value;
    element(`${sensor.key}-unit`).textContent = data.unit ?? "";
    element(`${sensor.key}-device`).textContent = `Sensor: ${data.deviceId ?? "Okänt sensor-ID"}`;
    element(`${sensor.key}-time`).textContent = formatTimestamp(data.timestamp);

    const status = element(`${sensor.key}-status`);
    status.textContent = "Senaste mätningen hämtad";
    status.className = "card-status success";
    return true;
}

async function fetchLatest(sensor) {
    const url = `${API_BASE_URL}${sensor.endpoint}`;

    try {
        const response = await fetch(url, {
            method: "GET",
            headers: { "Accept": "application/json" }
        });

        if (response.status === 404) {
            showError(sensor, "Ingen mätning finns ännu (404)");
            return false;
        }

        if (!response.ok) {
            showError(sensor, `API-fel: HTTP ${response.status}`);
            return false;
        }

        const data = await response.json();
        return showMeasurement(sensor, data);
    } catch (error) {
        console.error(`Fel vid hämtning av ${sensor.name}:`, error);
        showError(sensor, "API kunde inte nås");
        return false;
    }
}

async function refreshDashboard() {
    const results = await Promise.all(sensors.map(fetchLatest));
    const connection = element("connection-status");
    const connectionLabel = element("connection-label");
    const successfulCount = results.filter(Boolean).length;

    if (successfulCount === sensors.length) {
        connection.className = "connection online";
        connectionLabel.textContent = "Alla sensorer tillgängliga";
    } else if (successfulCount > 0) {
        connection.className = "connection";
        connectionLabel.textContent = `${successfulCount} av 3 sensorer tillgängliga`;
    } else {
        connection.className = "connection offline";
        connectionLabel.textContent = "API ej tillgängligt";
    }

    element("last-refresh").textContent =
        `Senaste kontroll: ${new Date().toLocaleTimeString("sv-SE")}`;
}

refreshDashboard();
setInterval(refreshDashboard, REFRESH_INTERVAL_MS);
