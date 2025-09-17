using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto2025_1.BD.Datos
{
    public class TablaTipoBase : EntityBase
    {
        [Required(ErrorMessage = "Campo obligatorio")]
        public string Nombre { get; set; } = "";
        [Required(ErrorMessage = "Campo obligatorio")]
        public bool EsExterno { get; set; } = false;
    }
}
