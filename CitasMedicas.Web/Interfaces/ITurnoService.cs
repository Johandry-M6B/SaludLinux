using CitasMedicas.Web.Data.Entities;

namespace CitasMedicas.Web.Interfaces;

public interface ITurnoService
{
    Task<Turno> GenerarTurnoAsync(string servicio);
    Task<Turno> LlamarSiguienteTurnoAsync(int cajaId, int funcionarioId);
    Task<bool>FinalizarTurnoAsync(int turnoId);
    Task<List<Turno>> ObtenerTurnosEnEsperaAsync();
    Task<List<Turno>> ObtenerTurnosAtendiendoAsync();
    Task ReiniciarTurnoAsync();
    Task<int> ObtenerSiguienteTurnoAsync();
    
}