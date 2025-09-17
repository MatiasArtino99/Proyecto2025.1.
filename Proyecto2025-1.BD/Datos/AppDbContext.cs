using Microsoft.EntityFrameworkCore;
using Proyecto2025_1.BD.Datos.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto2025_1.BD.Datos
{
    public class AppDbContext : DbContext
    {

        public  DbSet <Empleado> Empleados { get; set; }
        public DbSet<TipoEmpleado> TipoEmpleados { get; set; }
        public DbSet<Registro> Registros { get; set; }
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected AppDbContext()
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
