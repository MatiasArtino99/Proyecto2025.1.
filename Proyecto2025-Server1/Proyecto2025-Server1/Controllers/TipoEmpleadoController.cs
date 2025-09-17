using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto2025_1.BD.Datos;
using Proyecto2025_1.BD.Datos.Entity;
using System.Reflection.Metadata.Ecma335;

namespace Proyecto2025Server1.Controllers
{

    [ApiController]
    [Route("api/TipoEmpleado")]
    public class TipoEmpleadoController : ControllerBase
    {
        private readonly AppDbContext context;

        public TipoEmpleadoController(AppDbContext context)
        {
            this.context = context;
        }
        [HttpGet("GetTipoEmpleado")]
        public async Task<ActionResult<List<TipoEmpleado>>> GetTipoEmpleado()
        {
            var tipoEmpleado = await context.TipoEmpleados.ToListAsync();

            if (tipoEmpleado == null || tipoEmpleado.Count == 0)
            {
                return NotFound("No se encontraron tipos de empleados.");
            }
            if (tipoEmpleado.Count == 0)
            {
                return Ok("No se Cargaron tipos de empleados.");
            }
            return Ok(tipoEmpleado);
        }

        [HttpGet]
        public async Task<ActionResult<TipoEmpleado>> GetTipoEmpleadoById(int id)
        {
            var tipoEmpleado = await context.TipoEmpleados.FindAsync(id);
            if (tipoEmpleado == null)
            {
                return NotFound("Tipo de empleado no encontrado.");
            }
            return Ok(tipoEmpleado);
        }

        [HttpPost]
        public async Task<ActionResult<int>> Post(TipoEmpleado DTO)
        {
            await context.TipoEmpleados.AddAsync(DTO);
            await context.SaveChangesAsync();
            return Ok(DTO.ID);

        }



        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var existe = await context.TipoEmpleados.AnyAsync(x => x.ID == id);
            if (existe == false)
            {
                return NotFound("No existe este tipo de Empleado");
            }
            var tipoempleado = await context.TipoEmpleados.FirstOrDefaultAsync(x => x.ID == id);
            context.TipoEmpleados.Remove(tipoempleado);
            await context.SaveChangesAsync();
            return Ok("Tipo Empleado eliminado Correctamente");
        }

        [HttpPut]
        public async Task<ActionResult> Put(int id, TipoEmpleado DTO)
        {
           if (id != DTO.ID)
           {
                return BadRequest("Los ID de Tipo Empleado y DTO no coinciden");
           }
            var existe = await context.TipoEmpleados.AnyAsync(x => x.ID == id);
            if (!existe) 
            {
                return NotFound("No Existe el tipo de empleado buscado ");
            }
            context.Update(DTO);
            await context.SaveChangesAsync();
            return Ok("TipoEmpleado Actualizado");




    }
}
    }

