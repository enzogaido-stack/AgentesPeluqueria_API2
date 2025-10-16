using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AgentesPeluqueria_API.Data;
using AgentesPeluqueria_API.DTOs;
using AgentesPeluqueria_API.Models;
using System.Linq;

namespace AgentesPeluqueria_API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestDTO request)
        {
            var user = _context.Usuarios
                .FirstOrDefault(u => u.Login == request.Usuario && u.Pass == request.Password);

            if (user == null)
            {
                return Unauthorized(new
                {
                    Status = "401",
                    Message = "Usuario o contraseña incorrectos"
                });
            }

            // ✅ Obtenemos ApiKey del empleado (si tiene)
            string apiKey = "";
            if (user.IdEmpleado.HasValue && user.IdEmpleado.Value > 0)
            {
                var empleado = _context.Empleados
                    .FirstOrDefault(e => e.Id == user.IdEmpleado.Value);

                if (empleado != null && !string.IsNullOrEmpty(empleado.ApiKey))
                    apiKey = empleado.ApiKey;
            }

            // ✅ Generamos token
            var token = CreateToken(user);

            return Ok(new
            {
                Status = "200",
                Message = "Login correcto",
                Token = token,
                Token_Type = "Bearer",
                IdUsuario = user.IdUsuario,
                IdEmpleado = user.IdEmpleado,
                IdRol = user.IdRol,
                IdEmpresa = user.IdEmpresa,
                ApiKey = apiKey  // ✅ lo agregamos a la respuesta JSON
            });
        }

        // ✅ MÉTODO CORREGIDO - AHORA INCLUYE ApiKey DEL EMPLEADO
        private string CreateToken(Usuario user)
        {
            string idEmpleado = (user.IdEmpleado.HasValue && user.IdEmpleado.Value > 0)
                ? user.IdEmpleado.Value.ToString()
                : "0";

            string idRol = (user.IdRol.HasValue && user.IdRol.Value > 0)
                ? user.IdRol.Value.ToString()
                : "0";

            string idEmpresa = (user.IdEmpresa.HasValue && user.IdEmpresa.Value > 0)
                ? user.IdEmpresa.Value.ToString()
                : "0";

            // ✅ Buscar ApiKey del empleado (si tiene)
            string apiKey = "";
            if (user.IdEmpleado.HasValue && user.IdEmpleado.Value > 0)
            {
                var empleado = _context.Empleados
                    .FirstOrDefault(e => e.Id == user.IdEmpleado.Value);

                if (empleado != null && !string.IsNullOrEmpty(empleado.ApiKey))
                    apiKey = empleado.ApiKey;
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, user.Login ?? string.Empty),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim("IdEmpleado", idEmpleado),
                new Claim("IdRol", idRol),
                new Claim("IdEmpresa", idEmpresa),

                // ✅ Nuevo → ApiKey incluida en el token
                new Claim("ApiKey", apiKey)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config.GetValue<string>("AppSettings:Token")!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: _config.GetValue<string>("AppSettings:Issuer"),
                audience: _config.GetValue<string>("AppSettings:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }
    }
}
