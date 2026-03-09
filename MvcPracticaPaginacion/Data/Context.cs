using Microsoft.EntityFrameworkCore;
using MvcPracticaPaginacion.Models;

namespace MvcPracticaPaginacion.Data
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options)
            : base(options) { }

        public DbSet<Departamento> Departamentos { get; set; }

        public DbSet<Empleado> Empleados { get; set; }



    }
}