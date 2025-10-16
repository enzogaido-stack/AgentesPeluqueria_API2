namespace AgentesPeluqueria_API.DTOs
{
    public class HorarioLaboralDto
    {
        public int IdEmpleado { get; set; }      // Para saber de quién son los horarios
        public string DiaSemana { get; set; }     // Ej: "Lunes", "Martes", etc.
        public List<RangoHorarioDto> Horarios { get; set; } = new();
        public bool Activo { get; set; }          // Switch ON/OFF
    }

    public class RangoHorarioDto
    {
        public string HoraInicio { get; set; }    // Ej: "09:00"
        public string HoraFin { get; set; }       // Ej: "17:00"
    }
}
