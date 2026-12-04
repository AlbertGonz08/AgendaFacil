using AgendaFacil.Data;
using AgendaFacil.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgendaFacil.Controllers;

[Authorize]
public class ServiciosController : Controller
{
    private readonly AppDbContext _db;

    public ServiciosController(AppDbContext db)
    {
        _db = db;
    }

    // Listado de servicios (activos e inactivos)
    public async Task<IActionResult> Index()
    {
        var servicios = await _db.Servicios.OrderBy(s => s.Nombre).ToListAsync();
        return View(servicios);
    }

    public IActionResult Crear() => View();

    [HttpPost]
    public async Task<IActionResult> Crear(Servicio servicio)
    {
        if (!ModelState.IsValid)
        {
            return View(servicio);
        }

        servicio.Activo = true;
        _db.Servicios.Add(servicio);
        await _db.SaveChangesAsync();
        TempData["Mensaje"] = "Servicio registrado correctamente";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var servicio = await _db.Servicios.FindAsync(id);
        if (servicio == null) return NotFound();
        return View(servicio);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(Servicio servicio)
    {
        if (!ModelState.IsValid)
        {
            return View(servicio);
        }

        _db.Servicios.Update(servicio);
        await _db.SaveChangesAsync();
        TempData["Mensaje"] = "Servicio actualizado correctamente";
        return RedirectToAction(nameof(Index));
    }

    // Activa o desactiva un servicio (no se borra)
    [HttpPost]
    public async Task<IActionResult> CambiarEstado(int id)
    {
        var servicio = await _db.Servicios.FindAsync(id);
        if (servicio == null) return NotFound();

        servicio.Activo = !servicio.Activo;
        await _db.SaveChangesAsync();
        TempData["Mensaje"] = servicio.Activo ? "Servicio activado" : "Servicio desactivado";
        return RedirectToAction(nameof(Index));
    }
}