using System.Threading.Tasks;
using AgentesPeluqueria_API.DTOs;

namespace AgentesPeluqueria_API.Schedules
{
    public interface ICalApiClient
    {
        // SCHEDULE
        Task<object> GetScheduleAsync(int empleadoId);
        Task<object> GetScheduleWithApiKeyAsync(string apiKey);
        Task<object> UpdateScheduleAsync(int empleadoId, AvailabilityRequestDto disponibilidad);

        // DISPONIBILIDADES
        Task<object> ListAvailabilitiesAsync(int empleadoId);
        Task<object> CreateAvailabilityAsync(int empleadoId, AvailabilityRequestDto dto);
        Task<object> GetAvailabilityByIdAsync(int empleadoId, int availabilityId);
        Task<object> UpdateAvailabilityAsync(int empleadoId, int availabilityId, AvailabilityRequestDto dto);
        Task<object> DeleteAvailabilityAsync(int empleadoId, int availabilityId);

        // UTILIDAD
        Task<int> GetScheduleIdAsync(int empleadoId);

        // ✅ AGREGA ESTO (para excepciones reales v2)
        Task<object> CreateOverrideAsync(int empleadoId, string date, string startTime, string endTime);
    }
}
