using System.ComponentModel.DataAnnotations;

namespace CitasMedicas.Web.Data.Entities;

public class Afiliado
{
    [Key]
    public int Id { get; set; }
    [Required]
    [StringLength(20)]
    public string NumeroDocumento { get; set; }
    [Required]
    [StringLength(10)]
    public string TipoDocumento { get; set; }
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; }  
    [Required]
    [StringLength(100)]
    public string Apellidos { get; set; }
        
    [DataType(DataType.Date)]
    public DateTime FechaNacimiento { get; set; }
        
    [StringLength(200)]
    public string Direccion { get; set; }
        
    [Phone]
    [StringLength(20)]
    public string Telefono { get; set; }
        
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; }
        
    [Required]
    public string FotoBase64 { get; set; }
        
    [Required]
    public string CodigoQR { get; set; }
        
    public DateTime FechaRegistro { get; set; }
        
    public bool Activo { get; set; }
}