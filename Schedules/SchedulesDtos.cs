namespace AgentesPeluqueria_API.Schedules
{
    public class ScheduleRequestDto
    {
        public string? Name { get; set; }
        public string? TimeZone { get; set; }
        public List<AvailabilitySlotDto>? Availability { get; set; }
        public List<OverrideDto>? Overrides { get; set; }
    }

    public class AvailabilitySlotDto
    {
        public List<string>? Days { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
    }

    public class OverrideDto
    {
        public string? Date { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
    }
}
