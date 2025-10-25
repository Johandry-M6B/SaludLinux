using CitasMedicas.Web.Data;
using CitasMedicas.Web.Data.Entities;
using CitasMedicas.Web.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CitasMedicas.Web.Service;

public class TurnoService : ITurnoService
{
    private readonly ApplicationDbContext _context;

    public TurnoService(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<Turno> GenerarTurnoAsync(string servicio)
    {
        var numeroTurno = await ObtenerSiguienteTurnoAsync();

        var turno = new Turno
        {
            Numero = numeroTurno,
            Servicio = servicio,
            Fecha = DateTime.Now,
            Estado = "En Espera"
        };
        _context.Turnos.Add(turno);
        await _context.SaveChangesAsync();

        return turno;
    }

    public async Task<Turno> LlamarSiguienteTurnoAsync(int cajaId, int funcionarioId)
    {
        var turno = await _context.Turnos
            .Where(t => t.Estado == "En Espera")
            .OrderBy(t => t.Fecha)
            .FirstOrDefaultAsync();

        if (turno == null)
            return null;
        
        turno.Estado = "Atendiendo";
        turno.CajaId = cajaId;
        turno.FuncionarioId = funcionarioId;

        var caja = await _context.Cajas.FindAsync(cajaId);
        if (caja != null)
        {
            caja.TurnoActual = turno;
        }

        var historial = new HistorialAtencion
        {
            TurnoId = turno.Id,
            FuncionarioId = funcionarioId,
            CajaId = cajaId,
            FechaHoraInicio = DateTime.Now
        };
        _context.HistorialesAtencion.Add(historial);
        await _context.SaveChangesAsync();

        return turno;
    }

    public async Task<bool> FinalizarTurnoAsync(int turnoId)
    {
        var turno = await _context.Turnos.FindAsync(turnoId);
        if (turno == null)
            return false;
        
        turno.Estado = "Finalizado";
        
        var historial = await _context.HistorialesAtencion
            .Where(h => h.TurnoId == turnoId && h.FechaHoraFin == DateTime.MinValue)
            .FirstOrDefaultAsync();

        if (historial != null)
        {
            historial.FechaHoraFin = DateTime.Now;
            historial.TiempoAtencionSegundos =
                (int)(historial.FechaHoraFin - historial.FechaHoraInicio).TotalSeconds;
        }

        if (turno.CajaId.HasValue)
        {
            var caja = await _context.Cajas.FindAsync((turno.CajaId.Value));
            if (caja != null)
            {
                caja.TurnoActual = null;
            }
        }

        await _context.SaveChangesAsync();
        return true;

    }

    public async Task<List<Turno>> ObtenerTurnosEnEsperaAsync()
    {
        return await _context.Turnos
            .Where(t => t.Estado == "En Espera")
            .OrderBy(t => t.Numero)
            .ToListAsync();
    }

    public async Task<List<Turno>> ObtenerTurnosAtendiendoAsync()
    {
        return await _context.Turnos
            .Include(t => t.Caja)
            .Where(t => t.Estado == "Atendiendo")
            .ToListAsync();
    }

    public async Task ReiniciarTurnoAsync()
    {
        var hoy = DateTime.Today;
        var turnosHoy = await _context.Turnos
            .Where(t => t.Fecha.Date == hoy)
            .ToListAsync();
        
        _context.Turnos.RemoveRange(turnosHoy);
        await _context.SaveChangesAsync();
    }

    public async Task<int> ObtenerSiguienteTurnoAsync()
    {
        var hoy = DateTime.Today;
        var ultimoTurno = await _context.Turnos
            .Where(t => t.Fecha.Date == hoy)
            .OrderByDescending(t => t.Numero)
            .FirstOrDefaultAsync();
        
        return ultimoTurno?.Numero + 1 ?? 1;
    }
}