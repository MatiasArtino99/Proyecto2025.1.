using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto2025_1.BD.Datos;
using Proyecto2025_1.BD.Datos.Entity;
using System.Reflection.Metadata.Ecma335;

namespace Proyecto2025Server1.Controllers 
{
    [ApiController]
    [Route("api/Empleado")]
    public class EmpleadoController : ControllerBase
    {
            private readonly AppDbContext context;

            public EmpleadoController(AppDbContext context)
            {
                this.context = context;
            }
            [HttpGet("GetEmpleado")]
            public async Task<ActionResult<List<Empleado>>> GetEmpleado()
            {
                var Empleado = await context.Empleados.ToListAsync();

                if (Empleado == null || Empleado.Count == 0)
                {
                    return NotFound("No se encontraron  empleados.");
                }
                if (Empleado.Count == 0)
                {
                    return Ok("No se Cargaron  empleados.");
                }
                return Ok(Empleado);
            }

            [HttpGet]
            public async Task<ActionResult<Empleado>> GetEmpleadoById(int id)
            {
                var Empleado = await context.Empleados.FindAsync(id);
                if (Empleado == null)
                {
                    return NotFound("Empleado no encontrado.");
                }
                return Ok(Empleado);
            }

            [HttpPost]
            public async Task<ActionResult<int>> Post(Empleado DTO)
            {
                await context.Empleados.AddAsync(DTO);
                await context.SaveChangesAsync();
                return Ok(DTO.ID);

            }



            [HttpDelete("{id:int}")]
            public async Task<ActionResult> Delete(int id)
            {
                var existe = await context.Empleados.AnyAsync(x => x.ID == id);
                if (existe == false)
                {
                    return NotFound("No existe este Empleado");
                }
                var empleado = await context.Empleados.FirstOrDefaultAsync(x => x.ID == id);
                context.Empleados.Remove(empleado);
                await context.SaveChangesAsync();
                return Ok("Empleado eliminado Correctamente");
            }

            [HttpPut]
            public async Task<ActionResult> Put(int id, Empleado DTO)
            {
                if (id != DTO.ID)
                {
                    return BadRequest("Los ID de Empleado y DTO no coinciden");
                }
                var existe = await context.Empleados.AnyAsync(x => x.ID == id);
                if (!existe)
                {
                    return NotFound("No Existe el empleado buscado ");
                }
                context.Update(DTO);
                await context.SaveChangesAsync();
                return Ok("Empleado Actualizado");




            }
        }
    }


