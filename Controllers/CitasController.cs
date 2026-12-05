using AgendaFacil.Data;
using AgendaFacil.Models;
using AgendaFacil.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgendaFacil.Controllers;

[Authorize]
public class CitasController : Controller
{
    private readonly AppDbContext _db;
    private readonly DisponibilidadService _disponibilidad;

    public CitasController(AppDbContext db, DisponibilidadService disponibilidad)
    {
        _db = db;
        _disponibilidad = disponibilidad;
    }

    // Lista de citas con filtros opcionales por cliente, estilista y fecha
    public async Task<IActionResult> Index(int? clienteId, int? estilistaId, DateTime? fecha)
    {
        var consulta = _db.Citas
            .Include(c => c.Cliente)
            .Include(c => c.Servicio)
            .Include(c => c.Estilista)
            .AsQueryable();

        if (clienteId != null)
        {
            consulta = consulta.Where(c => c.ClienteId == clienteId);
        }

        if (estilistaId != null)
        {
            consulta = consulta.Where(c => c.EstilistaId == estilistaId);
        }

        if (fecha != null)
        {
            var dia = fecha.Value.Date;
            var siguiente = dia.AddDays(1);
            consulta = consulta.Where(c => c.Inicio >= dia && c.Inicio < siguiente);
        }

        ViewBag.Clientes = await _db.Clientes.OrderBy(c => c.Nombre).ToListAsync();
        ViewBag.Estilistas = await _db.Estilistas.OrderBy(e => e.Nombre).ToListAsync();
        ViewBag.ClienteId = clienteId;
        ViewBag.EstilistaId = estilistaId;
        ViewBag.Fecha = fecha;
        ViewBag.HayFiltros = clienteId != null || estilistaId != null || fecha != null;

        var citas = await consulta.OrderBy(c => c.Inicio).ToListAsync();
        return View(citas);
    }

    private async Task<CitaCrearVM?> ArmarVM(int servicioId, int estilistaId, DateTime inicio)
    {
        var servicio = await _db.Servicios.FirstOrDefaultAsync(s => s.Id == servicioId && s.Activo);
        var estilista = await _db.Estilistas.FirstOrDefaultAsync(e => e.Id == estilistaId && e.Activo);
        if (servicio == null || estilista == null) return null;

        return new CitaCrearVM
        {
            ServicioId = servicioId,
            EstilistaId = estilistaId,
            Inicio = inicio,
            Servicio = servicio,
            Estilista = estilista,
            Clientes = await _db.Clientes.OrderBy(c => c.Nombre).ToListAsync()
        };
    }

    public async Task<IActionResult> Crear(int servicioId, int estilistaId, DateTime inicio)
    {
        var vm = await ArmarVM(servicioId, estilistaId, inicio);
        if (vm == null) return NotFound();
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CitaCrearVM form)
    {
        var vm = await ArmarVM(form.ServicioId, form.EstilistaId, form.Inicio);
        if (vm == null) return NotFound();
        vm.ClienteId = form.ClienteId;

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        // No se permiten fechas ni horas pasadas
        if (form.Inicio <= DateTime.Now)
        {
            ModelState.AddModelError("", "No se puede agendar una cita en una fecha u hora pasada");
            return View(vm);
        }

        if (!await _db.Clientes.AnyAsync(c => c.Id == form.ClienteId))
        {
            ModelState.AddModelError("", "El cliente seleccionado no existe");
            return View(vm);
        }

        // Vuelve a revisar que el horario siga libre
        var libres = await _disponibilidad.ObtenerHorariosLibres(vm.Servicio!, vm.EstilistaId, form.Inicio.Date);
        if (!libres.Contains(form.Inicio))
        {
            ModelState.AddModelError("", "Ese horario ya no está disponible. Elija otro horario");
            return View(vm);
        }

        var cita = new Cita
        {
            ClienteId = form.ClienteId!.Value,
            ServicioId = form.ServicioId,
            EstilistaId = form.EstilistaId,
            Inicio = form.Inicio,
            Fin = form.Inicio.AddMinutes(vm.Servicio!.DuracionMinutos),
            Estado = "Programada"
        };

        _db.Citas.Add(cita);
        await _db.SaveChangesAsync();
        TempData["Mensaje"] = "Cita agendada correctamente";
        return RedirectToAction(nameof(Index));
    }

    // Pantalla que pide confirmar la cancelación
    public async Task<IActionResult> Cancelar(int id)
    {
        var cita = await _db.Citas
            .Include(c => c.Cliente)
            .Include(c => c.Servicio)
            .Include(c => c.Estilista)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (cita == null) return NotFound();

        if (cita.Estado != "Programada")
        {
            TempData["Error"] = "Solo se pueden cancelar citas programadas";
            return RedirectToAction(nameof(Index));
        }

        return View(cita);
    }

    // Cancela la cita (no se borra, cambia a estado Cancelada y libera el horario)
    [HttpPost, ActionName("Cancelar")]
    public async Task<IActionResult> CancelarConfirmado(int id)
    {
        var cita = await _db.Citas.FindAsync(id);
        if (cita == null) return NotFound();

        if (cita.Estado != "Programada")
        {
            TempData["Error"] = "Solo se pueden cancelar citas programadas";
            return RedirectToAction(nameof(Index));
        }

        cita.Estado = "Cancelada";
        await _db.SaveChangesAsync();
        TempData["Mensaje"] = "Cita cancelada correctamente";
        return RedirectToAction(nameof(Index));
    }
}