using Microsoft.EntityFrameworkCore;
using MiSistema.Models;

namespace MiSistema.Conexion
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Cita> Citas { get; set; }
        public DbSet<FotoNota> FotosNotas { get; set; }
        public DbSet<Gastos> Gastos { get; set; }
        public DbSet<HistorialClinico> HistorialesClinicos { get; set;
        }
        public DbSet<NotaClinica> NotasClinicas { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Tratamiento> Tratamientos { get; set; }
        public DbSet<CitaDetalle> CitasDetalles { get; set; }
        public DbSet<ConfiguracionHorario> ConfiguracionHorarios { get; set; }
        public DbSet<BloqueoAgenda> BloqueosAgenda { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
 
            modelBuilder.Entity<Pago>()
                .Property(p => p.MetodoPago)
                .HasConversion<string>();
   
            modelBuilder.Entity<Pago>()
                .Property(p => p.Estatus)
                .HasConversion<string>();

            modelBuilder.Entity<Cita>()
                .Property(c => c.Estatus)
                .HasConversion<string>();
        }

    }
}
