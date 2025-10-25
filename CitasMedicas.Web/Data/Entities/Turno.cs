using System.ComponentModel.DataAnnotations;

namespace CitasMedicas.Web.Data.Entities;

public class Turno
{
    [Key]
    public int Id { get; set; }
    [Required]
    public int Numero { get; set; }
    [Required]
    [StringLength(100)]
    public string Servicio { get; set; }
    public DateTime Fecha { get; set; }
    [Required]
    [StringLength(50)]
    public string Estado { get; set; }
    public int? CajaId { get; set; }
    public Caja Caja { get; set; }
    public int? FuncionarioId { get; set; }
    public Funcionario Funcionario { get; set; }
    
    
    
}




