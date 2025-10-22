using CitasMedicas.Web.Models;

namespace CitasMedicas.Web.Data.Entities;

public class Doctor(
    string nombre, 
    string apellido, 
    string direccion, 
    string telefono, 
    string correo, 
    string numeroDocumneto,
    DateOnly fecha,
    string especialidad) 
    : Persona(
        nombre, 
        apellido, 
        direccion, 
        telefono, 
        correo, 
        numeroDocumneto, 
        fecha)
{

    public string Especialidad => especialidad.ToLower().Trim();
}