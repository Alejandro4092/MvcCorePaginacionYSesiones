using Microsoft.EntityFrameworkCore;
using MvcCorePaginacionYSesiones.Models;

namespace MvcCorePaginacionYSesiones.Data
{
    public class HospitalContext : DbContext
    {
        public HospitalContext(DbContextOptions<HospitalContext> options)
            : base(options) { }

        public DbSet<Departamento> Departamentos { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<VistaDepartamento> VistaDepartamentos { get; set; }
    }
}
