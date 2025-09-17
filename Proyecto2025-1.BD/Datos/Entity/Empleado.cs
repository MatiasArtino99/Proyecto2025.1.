using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto2025_1.BD.Datos.Entity
{
    public class Empleado : EntityBase
    {
        [Required(ErrorMessage = "Campo obligatorio")]
        public string Nombre { get; set; }

        public TipoEmpleado? TipoEmpleado { get; set; } 


    }
}
