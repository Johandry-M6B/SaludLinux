using System.ComponentModel.DataAnnotations;

namespace CitasMedicas.Web.Data.Entities;

public class HistorialAtencion
{
    [Key]
    public int Id { get; set; }
        
    public int TurnoId { get; set; }
    public Turno Turno { get; set; }
        
    public int FuncionarioId { get; set; }
    public Funcionario Funcionario { get; set; }
        
    public int CajaId { get; set; }
    public Caja Caja { get; set; }
        
    public DateTime FechaHoraInicio { get; set; }
    public DateTime FechaHoraFin { get; set; }
        
    public int TiempoAtencionSegundos { get; set; }
        
    [StringLength(500)]
    public string Observaciones { get; set; }
}