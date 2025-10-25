using Microsoft.AspNetCore.Mvc;

namespace CitasMedicas.Web.Controllers;

public class DoctoresController : Controller
{
    // GET
    public IActionResult Index()
    {
        return Ok("Llegamos Cv");
    }
}