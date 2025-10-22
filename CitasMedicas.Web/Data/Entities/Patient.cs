using CitasMedicas.Web.Models;

namespace CitasMedicas.Web.Data.Entities;

public class Patient(
    string nombre, 
    string apellido, 
    string direccion, 
    string telefono, 
    string correo, 
    string numeroDocumneto, 
    DateOnly fecha,
    string eps) 
    : Persona(
        nombre, 
        apellido, 
        direccion, 
        telefono, 
        correo, 
        numeroDocumneto, 
        fecha)
{
    public string Eps { get; set; } = eps;
}