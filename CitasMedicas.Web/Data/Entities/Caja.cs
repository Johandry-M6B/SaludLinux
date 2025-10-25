using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CitasMedicas.Web.Data.Entities;

public class Caja
{
    [Key]
    public int Id { get; set; }
        
    [Required]
    [StringLength(50)]
    public string Nombre { get; set; }
        
    public bool Activa { get; set; }
        
    public int? FuncionarioActualId { get; set; }
    public Funcionario FuncionarioActual { get; set; }
        
    public int? TurnoActualId { get; set; }
    
    public Turno TurnoActual { get; set; }
}