using Proyecto2025_1.BD.Datos.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto2025_1.BD.Datos
{
    public class RegistrosBase : EntityBase
    {
        public DateTime FechaHora { get; set; }
        public string TipoRegistro { get; set; }
        public string Observacion { get; set; }

    }
}
