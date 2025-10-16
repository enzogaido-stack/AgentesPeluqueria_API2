using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using AgentesPeluqueria_API.Data;
using AgentesPeluqueria_API.Models;

namespace AgentesPeluqueria_API.Helpers
{
    public static class AuthHelper
    {
        // ✅ Obtener usuario actual desde Claims
        public static async Task<Usuario?> GetUsuarioActualAsync(ClaimsPrincipal user, ApplicationDbContext context)
        {
            var idUsuario = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(idUsuario)) return null;

            return await context.Usuarios.FindAsync(int.Parse(idUsuario));
        }

        // ✅ Obtener IdEmpleado desde token
        public static int GetEmpleadoIdFromToken(ClaimsPrincipal user)
        {
            var claim = user.FindFirst("IdEmpleado")?.Value;
            if (string.IsNullOrEmpty(claim) || claim == "0")
                throw new Exception("El token no contiene un IdEmpleado válido");

            return int.Parse(claim);
        }

        // ✅ Versión con ClaimsPrincipal (para controllers)
        public static class AuthHelperLegacy
        {
            public static async Task<string> GetApiKeyFromDbAsync(ApplicationDbContext context, int empleadoId)
            {
                var apiKey = await context.Empleados
                    .Where(e => e.Id == empleadoId)
                    .Select(e => e.ApiKey)
                    .FirstOrDefaultAsync();

                if (string.IsNullOrEmpty(apiKey))
                    throw new Exception("ApiKey no encontrada para este empleado");

                return apiKey;
            }
        }

        // ✅ ✅ NUEVA versión SIN ClaimsPrincipal (para CalApiClient)
        public static async Task<string> GetApiKeyAsync(ApplicationDbContext context, int empleadoId)
        {
            var apiKey = await context.Empleados
                .Where(e => e.Id == empleadoId)
                .Select(e => e.ApiKey)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(apiKey))
                throw new Exception("ApiKey no encontrada para este empleado");

            return apiKey;
        }

        // ✅ Validar rol administrador
        public static void VerifyAdminRole(ClaimsPrincipal user)
        {
            var rolId = user.FindFirst("IdRol")?.Value;
            if (rolId != "1")
                throw new Exception("No tienes permisos de administrador");
        }
    }
}
