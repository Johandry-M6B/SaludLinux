using CitasMedicas.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CitasMedicas.Web.Data;

public class ApplicationDbContext(DbContextOptions options) : DbContext(options)
{
public    DbSet<Doctor> Doctors { get; set; }
    
    
}

