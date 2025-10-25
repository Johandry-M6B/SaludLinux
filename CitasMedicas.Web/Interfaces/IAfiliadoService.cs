using CitasMedicas.Web.Data.Entities;

namespace CitasMedicas.Web.Interfaces;

public interface IAfiliadoService
{
    Task<Afiliado> RegistrarAfiliadoAsync(Afiliado afiliado, string fotoBase64);
    Task<Afiliado> ObtenerPorCodigoQRAsync(string codigoQR);
    Task<Afiliado> ObtenerPorDocumentoAsync(string documento);
    Task<bool> EliminarAfiliadoAsync(int id);
    Task<List<Afiliado>> ObtenerTodosAsync();
    string GenerarCodigoQR(string data);
}