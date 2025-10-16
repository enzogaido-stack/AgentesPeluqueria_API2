using Microsoft.AspNetCore.Mvc;
using AgentesPeluqueria_API.Data;
using AgentesPeluqueria_API.EventTypes;
using AgentesPeluqueria_API.Schedules;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using AgentesPeluqueria_API.Helpers;
using AgentesPeluqueria_API.DTOs;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace AgentesPeluqueria_API.Controllers
{
    [ApiController]
    [Route("api/tipos-evento")]
    public class TiposEventoController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ICalApiClient _calApiClient;


        public TiposEventoController(ApplicationDbContext context, ICalApiClient calApiClient)
        {
            _context = context;
            _calApiClient = calApiClient;
        }


        [HttpGet("mine")]
        [Authorize]
        public async Task<IActionResult> GetMySchedule()
        {
            try
            {
                int rolId = int.Parse(User.FindFirst("IdRol")?.Value ?? "0");
                int empresaId = int.Parse(User.FindFirst("IdEmpresa")?.Value ?? "0");

                var schedules = new List<object>();

                if (rolId != 7) // ADMIN
                {
                    var empleados = await _context.Empleados
                        .Where(e => e.IdEmpresa == empresaId && e.ApiKey != null)
                        .Select(e => new { e.Id, e.ApiKey, e.Nombre })
                        .ToListAsync();

                    if (!empleados.Any())
                        throw new Exception("No hay ApiKeys registradas para los empleados de esta empresa.");

                    foreach (var emp in empleados)
                    {
                        try
                        {
                            var result = await _calApiClient.GetScheduleWithApiKeyAsync(emp.ApiKey!);
                            schedules.Add(new { Empleado = emp.Nombre, EmpleadoId = emp.Id, ApiKey = emp.ApiKey, Data = result });
                        }
                        catch (Exception ex)
                        {
                            schedules.Add(new { Empleado = emp.Nombre, EmpleadoId = emp.Id, ApiKey = emp.ApiKey, Error = ex.Message });
                        }
                    }
                }
                else
                {
                    string? apiKey = User.FindFirst("ApiKey")?.Value;
                    if (string.IsNullOrEmpty(apiKey))
                        throw new Exception("El token no contiene una ApiKey válida.");

                    var result = await _calApiClient.GetScheduleWithApiKeyAsync(apiKey);
                    schedules.Add(new { ApiKey = apiKey, Data = result });
                }

                return Ok(new { Status = "200", Data = schedules });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = "500", Error = ex.Message });
            }
        }

        [HttpPut("mine")]
        [Authorize]
        public async Task<IActionResult> UpdateMySchedule([FromBody] AvailabilityRequestDto disponibilidad)
        {
            try
            {
                int empleadoId = AuthHelper.GetEmpleadoIdFromToken(User);
                var result = await _calApiClient.UpdateScheduleAsync(empleadoId, disponibilidad);
                return Ok(new { Status = "200", Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = "500", Error = ex.Message });
            }
        }

        [HttpGet("{empleadoId}")]
        [Authorize]
        public async Task<IActionResult> GetScheduleByAdmin(int empleadoId)
        {
            try
            {
                AuthHelper.VerifyAdminRole(User);
                var result = await _calApiClient.GetScheduleAsync(empleadoId);
                return Ok(new { Status = "200", Data = result });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { Status = "401", Error = ex.Message });
            }
        }

        [HttpPut("{empleadoId}")]
        [Authorize]
        public async Task<IActionResult> UpdateScheduleByAdmin(int empleadoId, [FromBody] AvailabilityRequestDto disponibilidad)
        {
            try
            {
                AuthHelper.VerifyAdminRole(User);
                var result = await _calApiClient.UpdateScheduleAsync(empleadoId, disponibilidad);
                return Ok(new { Status = "200", Data = result });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { Status = "401", Error = ex.Message });
            }
        }

        [HttpGet("admin/employees")]
        [Authorize]
        public async Task<IActionResult> GetEmployeesPaged(int page = 1, int pageSize = 1)
        {
            try
            {
                AuthHelper.VerifyAdminRole(User);

                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 1;

                var query = _context.Empleados
                    .Where(e => e.Activo == true && e.ApiKey != null && e.UserNameCal != null);

                var total = await query.CountAsync();
                var totalPages = (int)Math.Ceiling((double)total / pageSize);

                var empleados = await query
                    .OrderBy(e => e.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var result = new List<object>();

                foreach (var emp in empleados)
                {
                    try
                    {
                        var schedule = await _calApiClient.GetScheduleAsync(emp.Id);
                        result.Add(new { Empleado = emp.Nombre, EmpleadoId = emp.Id, Schedule = schedule });
                    }
                    catch (Exception ex)
                    {
                        result.Add(new { Empleado = emp.Nombre, EmpleadoId = emp.Id, Error = ex.Message });
                    }
                }

                return Ok(new { currentPage = page, totalPages, pageSize, totalEmployees = total, Data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = "500", Error = ex.Message });
            }

        }
    }
}


    
