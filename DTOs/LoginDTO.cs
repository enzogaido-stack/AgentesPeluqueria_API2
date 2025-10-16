namespace AgentesPeluqueria_API.DTOs
{
    public class LoginRequestDTO
    {
        public string Usuario { get; set; }
        public string Password { get; set; }
    }

    public class LoginResponseDTO
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public int IdUsuario { get; set; }
        public int? IdRol { get; set; }
        public int? IdEmpleado { get; set; }
        public int? IdEmpresa { get; set; }
    }
}
