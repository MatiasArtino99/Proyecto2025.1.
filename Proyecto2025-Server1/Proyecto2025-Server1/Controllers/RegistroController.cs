using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto2025_1.BD.Datos;
using Proyecto2025_1.BD.Datos.Entity;
using System.Reflection.Metadata.Ecma335;

namespace Proyecto2025Server1.Controllers
{
    [ApiController]
    [Route("api/Registro")]
    public class RegistroController : ControllerBase
    {
        private readonly AppDbContext context;

        public RegistroController(AppDbContext context)
        {
            this.context = context;
        }
        [HttpGet("GetRegistro")]
        public async Task<ActionResult<List<Registro>>> GetRegistro()
        {
            var registro = await context.Registros.ToListAsync();

            if (registro == null || registro.Count == 0)
            {
                return NotFound("No se encontraron registros.");
            }
            if (registro.Count == 0)
            {
                return Ok("No se Cargaron Registros.");
            }
            return Ok(registro);
        }

        [HttpGet]
        public async Task<ActionResult<Registro>> GetRegistroById(int id)
        {
            var registro = await context.Registros.FindAsync(id);
            if (registro == null)
            {
                return NotFound(" Registro no encontrado.");
            }
            return Ok(registro);
        }

        [HttpPost]
        public async Task<ActionResult<int>> Post(Registro DTO)
        {
            await context.Registros.AddAsync(DTO);
            await context.SaveChangesAsync();
            return Ok(DTO.ID);

        }



        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var existe = await context.Registros.AnyAsync(x => x.ID == id);
            if (existe == false)
            {
                return NotFound("No existe este registro");
            }
            var registro = await context.Registros.FirstOrDefaultAsync(x => x.ID == id);
            context.Registros.Remove(registro);
            await context.SaveChangesAsync();
            return Ok(" Registro eliminado Correctamente");
        }

        [HttpPut]
        public async Task<ActionResult> Put(int id, Registro DTO)
        {
            if (id != DTO.ID)
            {
                return BadRequest("Los ID de registro y DTO no coinciden");
            }
            var existe = await context.Registros.AnyAsync(x => x.ID == id);
            if (!existe)
            {
                return NotFound("No Existe el registro buscado ");
            }
            context.Update(DTO);
            await context.SaveChangesAsync();
            return Ok("Registro Actualizado");
        }

[HttpGet("PorFecha")]
        public async Task<ActionResult<List<Registro>>> GetRegistrosPorFecha([FromQuery] DateTime fecha)
        {
            
            var registros = await context.Registros
                .Where(r => r.FechaHora.Date == fecha.Date)
                .ToListAsync();

            if (registros == null || registros.Count == 0)
            {
                return NotFound("No se encontraron registros para la fecha seleccionada.");
            }

            return Ok(registros);
        
        }
    }
}
