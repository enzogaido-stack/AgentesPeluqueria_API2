namespace AgentesPeluqueria_API.EventTypes
{
    // Respuesta cruda desde Cal.com
    public class CalEventTypeResponse
    {
        public List<CalEventTypeDto> Data { get; set; } = new();
    }

    // Tipo de evento que devuelve Cal.com
    public class CalEventTypeDto
    {
        public int Id { get; set; }
        public string? Slug { get; set; }
        public string? Title { get; set; }
        public int Length { get; set; }  // minutos
        public bool? Hidden { get; set; }
    }

    // Lo que verá el frontend, mezclado con el estado local (base de datos)
    public class EventTypeViewDto
    {
        public int EmpleadoId { get; set; }
        public string? Empleado { get; set; }
        public int EventTypeId { get; set; }
        public string? Title { get; set; }
        public int Length { get; set; }   // duración en minutos
        public bool Activo { get; set; }  // ON/OFF guardado en EmpleadosTipoTurnos
    }
}
