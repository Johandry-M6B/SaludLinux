using System.ComponentModel.DataAnnotations;

namespace CitasMedicas.Web.Data.Entities;

public class Funcionario
{
    [Key]
    public int Id { get; set; }
        
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; }
        
    [Required]
    [StringLength(50)]
    public string Usuario { get; set; }
        
    [Required]
    [StringLength(255)]
    public string PasswordHash { get; set; }
        
    [Required]
    [StringLength(50)]
    public string Rol { get; set; }
        
    public bool Activo { get; set; }
}