using System.Net.Http;
using System.Text;
using System.Text.Json;
using AgentesPeluqueria_API.Data;
using AgentesPeluqueria_API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AgentesPeluqueria_API.Schedules
{
    public class CalApiClient : ICalApiClient
    {
        private readonly ApplicationDbContext _context;
        private readonly HttpClient _http;

        private static readonly JsonSerializerOptions _jsonOpts = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        // 👉 usa el valor que tengas configurado; si no, este funciona con v2
        private const string CalApiVersion = "2024-06-14";

        public CalApiClient(ApplicationDbContext context)
        {
            _context = context;
            _http = new HttpClient();
        }

        // ===== Helpers =====
        private async Task<string> GetApiKeyAsync(int empleadoId)
        {
            var apiKey = await _context.Empleados
                .Where(e => e.Id == empleadoId)
                .Select(e => e.ApiKey)
                .FirstOrDefaultAsync();

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new Exception($"No se encontró ApiKey para el empleado {empleadoId}");

            return apiKey;
        }

        public async Task<int> GetScheduleIdAsync(int empleadoId)
        {
            var scheduleId = await _context.Empleados
                .Where(e => e.Id == empleadoId)
                .Select(e => e.ScheduleId)
                .Cast<int?>()
                .FirstOrDefaultAsync();

            if (scheduleId == null || scheduleId <= 0)
                throw new Exception("ScheduleId no disponible para el empleado.");

            return scheduleId.Value;
        }

        // ===== Schedules / Event Types (v1) =====
        public async Task<object> GetScheduleAsync(int empleadoId)
        {
            string apiKey = await GetApiKeyAsync(empleadoId);
            return await GetScheduleWithApiKeyAsync(apiKey);
        }
        public async Task<object> ListOverridesAsync(int empleadoId)
        {
            var apiKey = await GetApiKeyAsync(empleadoId);
            var scheduleId = await GetScheduleIdAsync(empleadoId);

            var url = $"https://api.cal.com/v2/schedules/{scheduleId}";
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.TryAddWithoutValidation("Authorization", $"Bearer {apiKey}");
            request.Headers.TryAddWithoutValidation("cal-api-version", CalApiVersion);

            var response = await _http.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Error al obtener overrides (v2): {json}");

            return JsonSerializer.Deserialize<object>(json, _jsonOpts)!;
        }

        public async Task<object> GetScheduleWithApiKeyAsync(string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new Exception("API key no válida o vacía.");

            var url = $"https://api.cal.com/v1/event-types?apiKey={apiKey}";
            using var request = new HttpRequestMessage(HttpMethod.Get, url);

            var response = await _http.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Error al obtener schedule: {json}");

            return JsonSerializer.Deserialize<object>(json, _jsonOpts)!;
        }

        // ===== Availabilities =====
        // ✅ LISTAR con v2: GET /v2/schedules/{scheduleId} (devuelve availability[])
        public async Task<object> ListAvailabilitiesAsync(int empleadoId)
        {
            var apiKey = await GetApiKeyAsync(empleadoId);
            var scheduleId = await GetScheduleIdAsync(empleadoId);

            var url = $"https://api.cal.com/v2/schedules/{scheduleId}";
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.TryAddWithoutValidation("Authorization", $"Bearer {apiKey}");
            request.Headers.TryAddWithoutValidation("cal-api-version", CalApiVersion);

            var response = await _http.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Error al listar disponibilidades (v2): {json}");

            // La respuesta trae: { "status":"success", "data": { "id":..., "availability":[ ... ] } }
            return JsonSerializer.Deserialize<object>(json, _jsonOpts)!;
        }

        // ✅ CREAR (v1)
        public async Task<object> CreateAvailabilityAsync(int empleadoId, AvailabilityRequestDto dto)
        {
            if (dto.ScheduleId <= 0)
                dto.ScheduleId = await GetScheduleIdAsync(empleadoId);

            var apiKey = await GetApiKeyAsync(empleadoId);
            var url = $"https://api.cal.com/v1/availabilities?apiKey={apiKey}";
            var body = JsonSerializer.Serialize(dto);

            using var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };

            var response = await _http.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Error al crear disponibilidad: {json}");

            return JsonSerializer.Deserialize<object>(json, _jsonOpts)!;
        }

        // ✅ OBTENER POR ID (v1)
        public async Task<object> GetAvailabilityByIdAsync(int empleadoId, int availabilityId)
        {
            var apiKey = await GetApiKeyAsync(empleadoId);
            var url = $"https://api.cal.com/v1/availabilities/{availabilityId}?apiKey={apiKey}";

            using var request = new HttpRequestMessage(HttpMethod.Get, url);

            var response = await _http.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Error al obtener disponibilidad: {json}");

            return JsonSerializer.Deserialize<object>(json, _jsonOpts)!;
        }

        // ✅ EDITAR (v1)
        public async Task<object> UpdateAvailabilityAsync(int empleadoId, int availabilityId, AvailabilityRequestDto dto)
        {
            if (dto.ScheduleId <= 0)
                dto.ScheduleId = await GetScheduleIdAsync(empleadoId);

            var apiKey = await GetApiKeyAsync(empleadoId);
            var url = $"https://api.cal.com/v1/availabilities/{availabilityId}?apiKey={apiKey}";
            var body = JsonSerializer.Serialize(dto);

            using var request = new HttpRequestMessage(HttpMethod.Patch, url)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };

            var response = await _http.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Error al actualizar disponibilidad: {json}");

            return JsonSerializer.Deserialize<object>(json, _jsonOpts)!;
        }

        // ✅ ELIMINAR (v1)
        public async Task<object> DeleteAvailabilityAsync(int empleadoId, int availabilityId)
        {
            var apiKey = await GetApiKeyAsync(empleadoId);
            var url = $"https://api.cal.com/v1/availabilities/{availabilityId}?apiKey={apiKey}";

            using var request = new HttpRequestMessage(HttpMethod.Delete, url);

            var response = await _http.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Error al eliminar disponibilidad: {json}");

            return JsonSerializer.Deserialize<object>(json, _jsonOpts)!;
        }

        // ===== Schedules (update) — si no lo usás, podés dejarlo igual =====
        public async Task<object> UpdateScheduleAsync(int empleadoId, AvailabilityRequestDto disponibilidad)
        {
            var apiKey = await GetApiKeyAsync(empleadoId);
            var scheduleId = await GetScheduleIdAsync(empleadoId);

            var url = $"https://api.cal.com/v2/schedules/{scheduleId}";
            var body = JsonSerializer.Serialize(new
            {
                // ejemplo: podés mapear AvailabilityRequestDto -> formato v2 (days como strings, HH:mm)
                // acá dejo el body vacío para no romper si tu DTO no matchea v2 todavía
            });

            using var request = new HttpRequestMessage(HttpMethod.Patch, url)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };
            request.Headers.TryAddWithoutValidation("Authorization", $"Bearer {apiKey}");
            request.Headers.TryAddWithoutValidation("cal-api-version", CalApiVersion);

            var response = await _http.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Error al actualizar el schedule (v2): {json}");

            return JsonSerializer.Deserialize<object>(json, _jsonOpts)!;
        }

        // ✅ Crear una excepción real (override) en Cal v2
        public async Task<object> CreateOverrideAsync(int empleadoId, string date, string startTime, string endTime)
        {
            string apiKey = await GetApiKeyAsync(empleadoId);
            int scheduleId = await GetScheduleIdAsync(empleadoId);

            // 👉 Endpoint válido para tu instancia
            var url = $"https://api.cal.com/v1/overrides?apiKey={apiKey}";

            // Cal.com v1 usa datetimes completos en ISO
            string startIso = $"{date}T{startTime}:00.000Z"; // ej: 2025-11-01T09:00:00.000Z
            string endIso = $"{date}T{endTime}:00.000Z";   // ej: 2025-11-01T13:00:00.000Z

            var bodyObject = new
            {
                scheduleId = scheduleId,
                startTime = startIso,
                endTime = endIso
            };

            var bodyJson = JsonSerializer.Serialize(bodyObject);

            using var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(bodyJson, Encoding.UTF8, "application/json")
            };

            var response = await _http.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Error al crear override: {json}");

            return JsonSerializer.Deserialize<object>(json, _jsonOpts)!;
        }
    }
}
