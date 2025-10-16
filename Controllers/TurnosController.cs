using Microsoft.AspNetCore.Mvc;
using AgentesPeluqueria_API.Models;
using AgentesPeluqueria_API.DTOs;
using AgentesPeluqueria_API.Data;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace AgentesPeluqueria_API.Controllers
{
    [ApiController]
    [Route("api/turnos")]
    public class TurnosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TurnosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ GET /api/turnos/GetTurnosByWpIdAndEstadoAndIdEmpleado
        [HttpGet("GetTurnosByWpIdAndEstadoAndIdEmpleado")]
        [Authorize]
        public async Task<IActionResult> GetTurnos([FromQuery] string? wpId, [FromQuery] string? estado, [FromQuery] string? idEmpleado)
        {
            var idUsuario = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(idUsuario))
                return Unauthorized(new { Status = "401", Message = "No se pudo determinar el usuario desde el token." });

            int idUsr = int.Parse(idUsuario);
            var usuario = await _context.Usuarios.FindAsync(idUsr);
            if (usuario == null)
                return Unauthorized(new { Status = "401", Message = "El usuario no existe en la base de datos." });

            try
            {
                var query = _context.TurneroDinamicos.AsQueryable();

                // ✅ Si no es admin, solo puede ver sus turnos
                if (usuario.IdRol != 1)
                {
                    query = query.Where(t => t.IdEmpleado == usuario.IdEmpleado.ToString());
                }
                else
                {
                    if (!string.IsNullOrEmpty(idEmpleado))
                        query = query.Where(t => t.IdEmpleado == idEmpleado);
                }

                if (!string.IsNullOrEmpty(wpId))
                    query = query.Where(t => t.WpId == wpId);

                if (!string.IsNullOrEmpty(estado))
                    query = query.Where(t => t.Estado == estado);

                var data = await query.Select(t => new TurnoDto
                {
                    WpId = t.WpId,
                    Celular = t.Celular,
                    Nombre = t.Nombre,
                    Fecha = t.Fecha,
                    HorarioComienzoTexto = t.HorarioComienzoTexto,
                    HorarioFinTexto = t.HorarioFinTexto,
                    DuracionTexto = t.DuracionTexto,
                    UidCal = t.UidCal,
                    Id = t.Id,
                    NombrePeluquero = t.NombrePeluquero
                }).ToListAsync();

                return Ok(new { Status = "200", Data = data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "500", Error = ex.Message });
            }
        }

        [HttpGet("Usuarios")]
        public List<Usuario> GetUsuarios()
        {
            return _context.Usuarios.ToList();
        }

        // ✅ CALENDARIO con opción de agrupado para admin
        [Authorize]
        [HttpGet("calendario")]
        public async Task<IActionResult> GetTurnosCalendario([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] bool agrupado = false)
        {
            try
            {
                var idUsuario = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(idUsuario))
                    return Unauthorized(new { Status = "401", Message = "No se pudo determinar el usuario desde el token." });

                int idUsr = int.Parse(idUsuario);
                var usuario = await _context.Usuarios.FindAsync(idUsr);
                if (usuario == null)
                    return Unauthorized(new { Status = "401", Message = "El usuario no existe en la base de datos." });

                var query = _context.TurneroDinamicos.AsQueryable();

                // ✅ Empleado solo ve sus turnos
                if (usuario.IdRol != 1)
                {
                    query = query.Where(t => t.IdEmpleado == usuario.IdEmpleado.ToString());
                }

                // ✅ Si admin pide agrupado = true → se devuelve por empleado
                if (usuario.IdRol == 1 && agrupado)
                {
                    var dataAgrupada = await query
                        .OrderBy(t => t.Fecha)
                        .GroupBy(t => t.IdEmpleado)
                        .Select(g => new
                        {
                            EmpleadoId = g.Key,
                            Empleado = _context.Empleados.FirstOrDefault(e => e.Id.ToString() == g.Key)!.Nombre,
                            Turnos = g.Select(t => new TurnoDto
                            {
                                Id = t.Id,
                                WpId = t.WpId,
                                Celular = t.Celular,
                                Nombre = t.Nombre,
                                Fecha = t.Fecha,
                                HorarioComienzoTexto = t.HorarioComienzoTexto,
                                HorarioFinTexto = t.HorarioFinTexto,
                                DuracionTexto = t.DuracionTexto,
                                UidCal = t.UidCal,
                                NombrePeluquero = t.NombrePeluquero
                            }).ToList()
                        })
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToListAsync();

                    var total = await query.Select(t => t.IdEmpleado).Distinct().CountAsync();

                    return Ok(new
                    {
                        Status = "200",
                        Page = page,
                        PageSize = pageSize,
                        TotalRegistros = total,
                        TotalPaginas = (int)Math.Ceiling((double)total / pageSize),
                        Data = dataAgrupada
                    });
                }

                // ✅ Modo normal (empleado o admin sin agrupado)
                var totalTurnos = await query.CountAsync();

                var data = await query
                    .OrderBy(t => t.Fecha)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(t => new TurnoDto
                    {
                        Id = t.Id,
                        WpId = t.WpId,
                        Celular = t.Celular,
                        Nombre = t.Nombre,
                        Fecha = t.Fecha,
                        HorarioComienzoTexto = t.HorarioComienzoTexto,
                        HorarioFinTexto = t.HorarioFinTexto,
                        DuracionTexto = t.DuracionTexto,
                        UidCal = t.UidCal,
                        NombrePeluquero = t.NombrePeluquero
                    })
                    .ToListAsync();

                return Ok(new
                {
                    Status = "200",
                    Page = page,
                    PageSize = pageSize,
                    TotalRegistros = totalTurnos,
                    TotalPaginas = (int)Math.Ceiling((double)totalTurnos / pageSize),
                    Data = data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "500", Error = ex.Message });
            }
        }

        // ✅ POST /api/turnos/CreateTurno
        [HttpPost("CreateTurno")]
        public IActionResult CreateTurno([FromBody] TurnoDto turnoDto)
        {
            try
            {
                var turno = new TurneroDinamico
                {
                    WpId = turnoDto.WpId,
                    Celular = turnoDto.Celular,
                    Nombre = turnoDto.Nombre,
                    Fecha = turnoDto.Fecha,
                    HorarioComienzoTexto = turnoDto.HorarioComienzoTexto,
                    HorarioFinTexto = turnoDto.HorarioFinTexto,
                    DuracionTexto = turnoDto.DuracionTexto,
                    UidCal = turnoDto.UidCal,
                    NombrePeluquero = turnoDto.NombrePeluquero,
                    Estado = "pendiente",
                    EventTypeId = null,
                    IdCal = turnoDto.UidCal,
                    ApiKey = null,
                    IdEmpleado = null
                };

                _context.TurneroDinamicos.Add(turno);
                _context.SaveChanges();

                return Ok(new { Status = "200", Message = "Turno creado correctamente", Id = turno.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "500", Error = ex.Message });
            }
        }

        // ✅ PUT /api/turnos/UpdateTurno?id=xx&estado=xxx
        [HttpPut("UpdateTurno")]
        public IActionResult UpdateTurno([FromQuery] int id, [FromQuery] string estado)
        {
            try
            {
                var turno = _context.TurneroDinamicos.FirstOrDefault(t => t.Id == id);
                if (turno == null)
                {
                    return NotFound(new { Status = "404", Message = "Turno no encontrado" });
                }

                turno.Estado = estado;
                _context.SaveChanges();

                return Ok(new { Status = "200", Message = "Estado actualizado correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "500", Error = ex.Message });
            }
        }
    }
}
