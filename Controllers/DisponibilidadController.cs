using AgendaFacil.Data;
using AgendaFacil.Models;
using AgendaFacil.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgendaFacil.Controllers;

[Authorize]
public class DisponibilidadController : Controller
{
    private readonly AppDbContext _db;
    private readonly DisponibilidadService _disponibilidad;

    public DisponibilidadController(AppDbContext db, DisponibilidadService disponibilidad)
    {
        _db = db;
        _disponibilidad = disponibilidad;
    }

    public async Task<IActionResult> Index(int? servicioId, int? estilistaId, DateTime? fecha)
    {
        var vm = new DisponibilidadVM
        {
            ServicioId = servicioId,
            EstilistaId = estilistaId,
            Fecha = fecha,
            // Solo servicios y estilistas activos
            Servicios = await _db.Servicios.Where(s => s.Activo).OrderBy(s => s.Nombre).ToListAsync(),
            Estilistas = await _db.Estilistas.Where(e => e.Activo).OrderBy(e => e.Nombre).ToListAsync()
        };

        // Primera vez que se abre la pantalla solo se muestra el formulario
        if (servicioId == null && estilistaId == null && fecha == null)
        {
            return View(vm);
        }

        if (servicioId == null || estilistaId == null || fecha == null)
        {
            vm.Error = "Seleccione el servicio, el estilista y la fecha";
            return View(vm);
        }

        if (fecha.Value.Date < DateTime.Today)
        {
            vm.Error = "No se puede consultar una fecha pasada";
            return View(vm);
        }

        var servicio = vm.Servicios.FirstOrDefault(s => s.Id == servicioId);
        var estilista = vm.Estilistas.FirstOrDefault(e => e.Id == estilistaId);
        if (servicio == null || estilista == null)
        {
            vm.Error = "El servicio o el estilista seleccionado no está disponible";
            return View(vm);
        }

        var dia = (int)fecha.Value.DayOfWeek;
        var trabaja = await _db.Horarios.AnyAsync(h => h.EstilistaId == estilista.Id && h.DiaSemana == dia);
        if (!trabaja)
        {
            vm.Error = "El estilista no trabaja ese día";
            return View(vm);
        }

        vm.Consultado = true;
        vm.Horarios = await _disponibilidad.ObtenerHorariosLibres(servicio, estilista.Id, fecha.Value);
        return View(vm);
    }
}