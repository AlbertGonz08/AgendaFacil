using AgendaFacil.Data;
using AgendaFacil.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgendaFacil.Controllers;

[Authorize]
public class ClientesController : Controller
{
    private readonly AppDbContext _db;

    public ClientesController(AppDbContext db)
    {
        _db = db;
    }

    // Listado de clientes
    public async Task<IActionResult> Index()
    {
        var clientes = await _db.Clientes.OrderBy(c => c.Nombre).ToListAsync();
        return View(clientes);
    }

    
    public IActionResult Crear() => View();

    // Guarda el cliente
    [HttpPost]
    public async Task<IActionResult> Crear(Cliente cliente)
    {
        // No permite dos clientes con el mismo teléfono
        if (await _db.Clientes.AnyAsync(c => c.Telefono == cliente.Telefono))
        {
            ModelState.AddModelError("Telefono", "Ya existe un cliente con ese teléfono");
        }

        // Si falta un campo obligatorio, muestra el error y no guarda
        if (!ModelState.IsValid)
        {
            return View(cliente);
        }

        _db.Clientes.Add(cliente);
        await _db.SaveChangesAsync();
        TempData["Mensaje"] = "Cliente registrado correctamente";
        return RedirectToAction(nameof(Index));
    }
}