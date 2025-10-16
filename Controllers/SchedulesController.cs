using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgentesPeluqueria_API.Schedules;
using AgentesPeluqueria_API.Data;
using AgentesPeluqueria_API.Helpers;
using AgentesPeluqueria_API.DTOs;
using System.Text.Json;

namespace AgentesPeluqueria_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SchedulesController : ControllerBase
    {
        private readonly ICalApiClient _calApiClient;
        private readonly ApplicationDbContext _context;

        public SchedulesController(ICalApiClient calApiClient, ApplicationDbContext context)
        {
            _calApiClient = calApiClient;
            _context = context;
        }

        // === UTIL ===
        private async Task<(int EmpleadoId, bool IsAdmin)> ResolveEmpleadoIdAsync(int? empleadoIdArg)
        {
            int rolId = int.Parse(User.FindFirst("IdRol")?.Value ?? "0");
            bool isAdmin = rolId != 7;

            if (isAdmin && empleadoIdArg.HasValue)
                return (empleadoIdArg.Value, true);

            return (AuthHelper.GetEmpleadoIdFromToken(User), false);
        }


        [HttpGet("disponibilidad")]
        [Authorize]
        public async Task<IActionResult> ListarDisponibilidad([FromQuery] int? empleadoId = null)
        {
            try
            {
                var ctx = await ResolveEmpleadoIdAsync(empleadoId);
                var data = await _calApiClient.ListAvailabilitiesAsync(ctx.EmpleadoId);
                return Ok(new { Status = "200", Data = data });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = "500", Error = ex.Message });
            }
        }

        // ✔ POST → Crear rango (uno o varios días)
        [HttpPost("disponibilidad")]
        [Authorize]
        public async Task<IActionResult> CrearRango([FromBody] AvailabilityRequestDto dto, [FromQuery] int? empleadoId = null)
        {
            try
            {
                var ctx = await ResolveEmpleadoIdAsync(empleadoId);
                var result = await _calApiClient.CreateAvailabilityAsync(ctx.EmpleadoId, dto);
                return Ok(new { Status = "200", Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = "500", Error = ex.Message });
            }
        }

        // ✔ PATCH → Editar rango existente
        [HttpPatch("disponibilidad/{availabilityId:int}")]
        [Authorize]
        public async Task<IActionResult> EditarRango(int availabilityId, [FromBody] AvailabilityRequestDto dto, [FromQuery] int? empleadoId = null)
        {
            try
            {
                var ctx = await ResolveEmpleadoIdAsync(empleadoId);
                var result = await _calApiClient.UpdateAvailabilityAsync(ctx.EmpleadoId, availabilityId, dto);
                return Ok(new { Status = "200", Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = "500", Error = ex.Message });
            }
        }

        // ✔ DELETE → Eliminar rango
        [HttpDelete("disponibilidad/{availabilityId:int}")]
        [Authorize]
        public async Task<IActionResult> EliminarRango(int availabilityId, [FromQuery] int? empleadoId = null)
        {
            try
            {
                var ctx = await ResolveEmpleadoIdAsync(empleadoId);
                var result = await _calApiClient.DeleteAvailabilityAsync(ctx.EmpleadoId, availabilityId);
                return Ok(new { Status = "200", Message = "Rango eliminado", Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = "500", Error = ex.Message });
            }
        }

        // ✔ Cambiar estado del día (ON/OFF)
        // Strategy:
        //  - activo=false => eliminamos TODOS los rangos del día
        //  - activo=true  => si no hay rangos, podemos crear uno por defecto (opcional)
        public class ToggleDiaDto
        {
            public int Day { get; set; } // 1..7
            public bool Activo { get; set; }
            // Opcional si querés crear uno por defecto al activar:
            public string? StartTime { get; set; } // "1970-01-01T09:00:00.000Z"
            public string? EndTime { get; set; }   // "1970-01-01T17:00:00.000Z"
        }

        [HttpPatch("disponibilidad/dia/estado")]
        [Authorize]
        public async Task<IActionResult> ToggleDia([FromBody] ToggleDiaDto dto, [FromQuery] int? empleadoId = null)
        {
            try
            {
                var ctx = await ResolveEmpleadoIdAsync(empleadoId);

                // 1) Traer todas las disponibilidades del schedule
                var listObj = await _calApiClient.ListAvailabilitiesAsync(ctx.EmpleadoId);

                // La respuesta es dinámica; la tratamos como JsonElement para filtrar por day
                var json = JsonSerializer.Serialize(listObj);
                var root = JsonSerializer.Deserialize<JsonElement>(json);
                var items = root.TryGetProperty("data", out var dataProp) ? dataProp : root;

                var toDelete = new List<int>();
                foreach (var el in items.EnumerateArray())
                {
                    if (el.TryGetProperty("days", out var daysProp))
                    {
                        var days = daysProp.EnumerateArray().Select(d => d.GetInt32());
                        if (days.Contains(dto.Day) && el.TryGetProperty("id", out var idProp))
                        {
                            toDelete.Add(idProp.GetInt32());
                        }
                    }
                }

                if (!dto.Activo)
                {
                    // OFF: eliminamos todos los rangos de ese día
                    foreach (var id in toDelete)
                        await _calApiClient.DeleteAvailabilityAsync(ctx.EmpleadoId, id);

                    return Ok(new { Status = "200", Message = $"Día {dto.Day} desactivado (se eliminaron {toDelete.Count} rangos)." });
                }
                else
                {
                    // ON: si no hay rangos y vienen horas -> creamos uno
                    if (toDelete.Count == 0 && !string.IsNullOrWhiteSpace(dto.StartTime) && !string.IsNullOrWhiteSpace(dto.EndTime))
                    {
                        var req = new AvailabilityRequestDto
                        {
                            Days = new List<int> { dto.Day },
                            StartTime = dto.StartTime!,
                            EndTime = dto.EndTime!
                        };
                        var created = await _calApiClient.CreateAvailabilityAsync(ctx.EmpleadoId, req);
                        return Ok(new { Status = "200", Message = $"Día {dto.Day} activado y creado rango por defecto.", Data = created });
                    }

                    return Ok(new { Status = "200", Message = $"Día {dto.Day} activado (ya tenía {toDelete.Count} rangos)." });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = "500", Error = ex.Message });
            }
        }

        // ============================================================
        // EXCEPCIONES (Bloqueos puntuales)
        // ============================================================

        // ✔ GET → Listar excepciones actuales (usamos mismo endpoint de availabilities con scheduleId)
        [HttpGet("excepciones")]
        [Authorize]
        public async Task<IActionResult> ListarExcepciones([FromQuery] int? empleadoId = null)
        {
            try
            {
                var ctx = await ResolveEmpleadoIdAsync(empleadoId);
                var fullData = await _calApiClient.ListAvailabilitiesAsync(ctx.EmpleadoId);

                // Convertimos la respuesta a JsonElement para leer availability y overrides
                var json = JsonSerializer.Serialize(fullData);
                var root = JsonSerializer.Deserialize<JsonElement>(json);

                /*
                 * Estructura esperada:
                 * {
                 *   "status": "success",
                 *   "data": {
                 *      "id": ...,
                 *      "availability": [...],
                 *      "overrides": [...]
                 *   }
                 * }
                 */

                if (root.TryGetProperty("data", out var dataProp) &&
                    dataProp.TryGetProperty("data", out var innerData) &&
                    innerData.TryGetProperty("overrides", out var overridesArr))
                {
                    return Ok(new
                    {
                        Status = "200",
                        Data = overridesArr
                    });
                }

                // Si no hay overrides reales
                return Ok(new { Status = "200", Data = Array.Empty<object>() });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = "500", Error = ex.Message });
            }
        }

        // ✔ POST → Crear excepción (usamos el mismo formato DTO acordado)
        [HttpPost("excepciones")]
        [Authorize]
        public async Task<IActionResult> CrearExcepcion([FromBody] OverrideRequestDto dto, [FromQuery] int? empleadoId = null)
        {
            try
            {
                var ctx = await ResolveEmpleadoIdAsync(empleadoId);
                var result = await _calApiClient.CreateOverrideAsync(
                    ctx.EmpleadoId,
                    dto.Date,
                    dto.StartTime,
                    dto.EndTime
                );

                return Ok(new { Status = "200", Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = "500", Error = ex.Message });
            }
        }


        // ✔ DELETE → Eliminar excepción por availabilityId
        [HttpDelete("excepciones/{availabilityId:int}")]
        [Authorize]
        public async Task<IActionResult> EliminarExcepcion(int availabilityId, [FromQuery] int? empleadoId = null)
        {
            try
            {
                var ctx = await ResolveEmpleadoIdAsync(empleadoId);
                var result = await _calApiClient.DeleteAvailabilityAsync(ctx.EmpleadoId, availabilityId);
                return Ok(new { Status = "200", Message = "Excepción eliminada", Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = "500", Error = ex.Message });
            }
        }



        
        }
    }

