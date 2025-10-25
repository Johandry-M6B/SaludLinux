using CitasMedicas.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CitasMedicas.Web.Data;

public class ApplicationDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Turno> Turnos { get; set; }
    public DbSet<Caja> Cajas { get; set; }
    public DbSet<Funcionario> Funcionarios { get; set; }
    public DbSet<HistorialAtencion> HistorialesAtencion { get; set; }
    public DbSet<Afiliado> Afiliados { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar la relación uno a uno entre Caja y TurnoActual
            modelBuilder.Entity<Caja>()
                .HasOne(c => c.TurnoActual)
                .WithOne()
                .HasForeignKey<Caja>(c => c.TurnoActualId)
                .IsRequired(false);

            // Configurar la relación entre Caja y FuncionarioActual
            modelBuilder.Entity<Caja>()
                .HasOne(c => c.FuncionarioActual)
                .WithMany()
                .HasForeignKey(c => c.FuncionarioActualId)
                .IsRequired(false);

            // Configurar la relación entre Turno y Caja
            modelBuilder.Entity<Turno>()
                .HasOne(t => t.Caja)
                .WithMany()
                .HasForeignKey(t => t.CajaId)
                .IsRequired(false);

            // Configurar la relación entre Turno y Funcionario
            modelBuilder.Entity<Turno>()
                .HasOne(t => t.Funcionario)
                .WithMany()
                .HasForeignKey(t => t.FuncionarioId)
                .IsRequired(false);

            // Configurar relaciones para HistorialAtencion
            modelBuilder.Entity<HistorialAtencion>()
                .HasOne(ha => ha.Turno)
                .WithMany()
                .HasForeignKey(ha => ha.TurnoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HistorialAtencion>()
                .HasOne(ha => ha.Funcionario)
                .WithMany()
                .HasForeignKey(ha => ha.FuncionarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HistorialAtencion>()
                .HasOne(ha => ha.Caja)
                .WithMany()
                .HasForeignKey(ha => ha.CajaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuraciones adicionales para mejorar el modelo
            modelBuilder.Entity<Afiliado>()
                .HasIndex(a => a.NumeroDocumento)
                .IsUnique();

            modelBuilder.Entity<Funcionario>()
                .HasIndex(f => f.Usuario)
                .IsUnique();

            modelBuilder.Entity<Turno>()
                .HasIndex(t => t.Numero)
                .IsUnique();

            modelBuilder.Entity<Turno>()
                .Property(t => t.Estado)
                .HasConversion<string>();
            // Seed initial data for Cajas
            modelBuilder.Entity<Caja>().HasData(
                new Caja { Id = 1, Nombre = "Caja 1", Activa = false },
                new Caja { Id = 2, Nombre = "Caja 2", Activa = false },
                new Caja { Id = 3, Nombre = "Caja 3", Activa = false }
            );
        }

}

