namespace CitasMedicas.Web.Models;

public abstract class Persona(
    string nombre, 
    string apellido, 
    string direccion, 
    string telefono, 
    string correo, 
    string numeroDocumneto,
    DateOnly Fecha)
{
    public Guid Id => Guid.NewGuid();

    public string Nombre => nombre;

    public string Apellido => apellido;

    public string Direccion => direccion;

    public string Telefono => telefono;

    public string Correo => correo;

    public string NumeroDocumneto => numeroDocumneto;
    public DateTime Fecha => DateTime.Now;
}