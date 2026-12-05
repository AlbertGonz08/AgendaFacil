using AgendaFacil.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgendaFacil.Controllers;

[Authorize]
public class AgendaController : Controller
{
    private readonly AppDbContext _db;

    public AgendaController(AppDbContext db)
    {
        _db = db;
    }

    // Citas de un día por defecto hoy y ordenadas por hora
    public async Task<IActionResult> Index(DateTime? fecha)
    {
        var dia = (fecha ?? DateTime.Today).Date;
        var siguiente = dia.AddDays(1);

        var citas = await _db.Citas
            .Include(c => c.Cliente)
            .Include(c => c.Servicio)
            .Include(c => c.Estilista)
            .Where(c => c.Estado == "Programada" && c.Inicio >= dia && c.Inicio < siguiente)
            .OrderBy(c => c.Inicio)
            .ToListAsync();

        ViewBag.Fecha = dia;
        ViewBag.EsHoy = dia == DateTime.Today;
        return View(citas);
    }
}