namespace AgentesPeluqueria_API.DTOs
{
    public class AvailabilityRequestDto
    {
        public int ScheduleId { get; set; }        // ← lo completamos si viene en 0
        public List<int> Days { get; set; } = new(); // 1..7 según Cal.com (o el mapping que uses)
        public string StartTime { get; set; }      // "1970-01-01T09:00:00.000Z"
        public string EndTime { get; set; }        // "1970-01-01T12:00:00.000Z"
    }
}
