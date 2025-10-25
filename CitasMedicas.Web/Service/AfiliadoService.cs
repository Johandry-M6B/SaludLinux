using System.Drawing;
using CitasMedicas.Web.Data;
using CitasMedicas.Web.Data.Entities;
using CitasMedicas.Web.Interfaces;
using Microsoft.EntityFrameworkCore;
using QRCoder;

namespace CitasMedicas.Web.Service;

public class AfiliadoService : IAfiliadoService
{
    private readonly ApplicationDbContext _context;
    public AfiliadoService(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<Afiliado> RegistrarAfiliadoAsync(Afiliado afiliado, string fotoBase64)
    {
        var codigoUnico = $"AFL-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
       
        afiliado.CodigoQR = codigoUnico;
        afiliado.FotoBase64 = fotoBase64;
        afiliado.FechaRegistro = DateTime.Now;
        afiliado.Activo = true;
        
        _context.Afiliados.Add(afiliado);
        await  _context.SaveChangesAsync();
        
        return afiliado;
    }

    public async Task<Afiliado> ObtenerPorCodigoQRAsync(string codigoQR)
    {
        return await _context.Afiliados
            .FirstOrDefaultAsync(a => a.CodigoQR == codigoQR && a.Activo);
    }

    public async Task<Afiliado> ObtenerPorDocumentoAsync(string documento)
    {
        return await _context.Afiliados
            .FirstOrDefaultAsync(a => a.NumeroDocumento == documento && a.Activo);
    }

    public async Task<bool> EliminarAfiliadoAsync(int id)
    {
        var afiliado = await _context.Afiliados.FindAsync(id);
        if (afiliado == null)
            return false;
        
        afiliado.Activo = false;
        await _context.SaveChangesAsync();
        
        return true;
    }

    public async Task<List<Afiliado>> ObtenerTodosAsync()
    {
        return await _context.Afiliados
            .Where(a => a.Activo)
            .OrderByDescending(a => a.FechaRegistro)
            .ToListAsync();
    }

    public string GenerarCodigoQR(string data)
    {
        using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
        {
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
            using (QRCode qrCode = new QRCode(qrCodeData))
            {
                using (Bitmap qrCodeImage = qrCode.GetGraphic(20))
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        qrCodeImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        byte[] byteImage = ms.ToArray();
                        return Convert.ToBase64String(byteImage);
                    }
                }
            }
        }
        
    }
}