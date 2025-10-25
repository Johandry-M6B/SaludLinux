using System.ComponentModel.DataAnnotations;

namespace CitasMedicas.Web.Models;

public abstract class Persona(Guid id, string nombre, string apellido, string dirrecion, string correo,string documento)
{
    [Key]
    [StringLength(10)]
    public string Documeto { get; set; } = documento;
    [Required,StringLength(50)]
    public string Nombre { get; set; } = nombre;
    [Required,StringLength(50)]
    public string Apellido { get; set; } = apellido;
    [Required,StringLength(100)]
    public string Dirrecion { get; set; } = dirrecion;
    [Required,StringLength(100)]
    public string Correo { get; set; } = correo;
    [Required]
    public Guid Id { get; set; } = id;
    




}