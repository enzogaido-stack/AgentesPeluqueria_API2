using System.Net.Http.Headers;
using System.Text.Json;
using AgentesPeluqueria_API.Data;
using AgentesPeluqueria_API.EventTypes;
using Microsoft.EntityFrameworkCore;

namespace AgentesPeluqueria_API.Services
{
    public interface ICalEventTypesClient
    {
        Task<List<CalEventTypeDto>> GetEventTypesAsync(int empleadoId);
    }

    public class CalEventTypesClient : ICalEventTypesClient
    {
        private readonly ApplicationDbContext _context;
        private readonly HttpClient _http;

        public CalEventTypesClient(ApplicationDbContext context)
        {
            _context = context;
            _http = new HttpClient();
        }

        public async Task<List<CalEventTypeDto>> GetEventTypesAsync(int empleadoId)
        {
            // 1️⃣ Buscar empleado en la base de datos
            var empleado = await _context.Empleados
                .FirstOrDefaultAsync(e => e.Id == empleadoId);

            if (empleado == null || string.IsNullOrEmpty(empleado.ApiKey))
                throw new Exception("El empleado no tiene una API Key configurada");

            // 2️⃣ Llamar a la API de Cal.com
            var url = "https://api.cal.com/v1/event-types";

            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", empleado.ApiKey);

            var response = await _http.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                throw new Exception($"Error Cal.com → {response.StatusCode}");

            // 3️⃣ Leer resultado
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<CalEventTypeResponse>(
                json,
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

            return result?.Data ?? new List<CalEventTypeDto>();
        }
    }
}
