using AgendaFacil.Data;
using AgendaFacil.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgendaFacil.Controllers;

[Authorize]
public class EstilistasController : Controller
{
    private readonly AppDbContext _db;

    private static readonly string[] NombresDias =
        { "Domingo", "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado" };

    
    private static readonly int[] OrdenDias = { 1, 2, 3, 4, 5, 6, 0 };

    public EstilistasController(AppDbContext db)
    {
        _db = db;
    }

    // Crea las 7 filas vacías del horario
    private static List<HorarioDia> DiasVacios() =>
        OrdenDias.Select(d => new HorarioDia { DiaSemana = d, NombreDia = NombresDias[d] }).ToList();

    // Valida las horas de cada día
    private void ValidarHorarios(EstilistaForm form)
    {
        var hayDiaValido = false;
        var hayErrorHorario = false;

        foreach (var d in form.Dias)
        {
            if (d.HoraInicio == null && d.HoraFin == null) continue; // no trabaja ese día

            if (d.HoraInicio == null || d.HoraFin == null)
            {
                ModelState.AddModelError("", $"{d.NombreDia}: indica la hora de inicio y la de fin");
                hayErrorHorario = true;
            }
            else if (d.HoraFin <= d.HoraInicio)
            {
                ModelState.AddModelError("", $"{d.NombreDia}: la hora de fin debe ser mayor que la de inicio");
                hayErrorHorario = true;
            }
            else
            {
                hayDiaValido = true;
            }
        }

        if (!hayDiaValido && !hayErrorHorario)
        {
            ModelState.AddModelError("", "Debe definir el horario de al menos un día");
        }
    }

    // Listado de estilistas con su horario
    public async Task<IActionResult> Index()
    {
        var estilistas = await _db.Estilistas
            .Include(e => e.Horarios)
            .OrderBy(e => e.Nombre)
            .ToListAsync();
        return View(estilistas);
    }

    public IActionResult Crear()
    {
        return View(new EstilistaForm { Dias = DiasVacios() });
    }

    [HttpPost]
    public async Task<IActionResult> Crear(EstilistaForm form)
    {
        ValidarHorarios(form);
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var estilista = new Estilista { Nombre = form.Nombre, Activo = true };
        foreach (var d in form.Dias.Where(d => d.HoraInicio != null && d.HoraFin != null))
        {
            estilista.Horarios.Add(new HorarioEstilista
            {
                DiaSemana = d.DiaSemana,
                HoraInicio = d.HoraInicio!.Value,
                HoraFin = d.HoraFin!.Value
            });
        }

        _db.Estilistas.Add(estilista);
        await _db.SaveChangesAsync();
        TempData["Mensaje"] = "Estilista registrado correctamente";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var estilista = await _db.Estilistas.Include(e => e.Horarios).FirstOrDefaultAsync(e => e.Id == id);
        if (estilista == null) return NotFound();

        var form = new EstilistaForm
        {
            Id = estilista.Id,
            Nombre = estilista.Nombre,
            Activo = estilista.Activo,
            Dias = DiasVacios()
        };

        // Rellena las horas de los días que ya tienen horario
        foreach (var h in estilista.Horarios)
        {
            var dia = form.Dias.First(d => d.DiaSemana == h.DiaSemana);
            dia.HoraInicio = h.HoraInicio;
            dia.HoraFin = h.HoraFin;
        }

        return View(form);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(EstilistaForm form)
    {
        ValidarHorarios(form);
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var estilista = await _db.Estilistas.FindAsync(form.Id);
        if (estilista == null) return NotFound();

        estilista.Nombre = form.Nombre;

        // Borra el horario anterior y guarda el nuevo
        var anteriores = _db.Horarios.Where(h => h.EstilistaId == form.Id);
        _db.Horarios.RemoveRange(anteriores);

        foreach (var d in form.Dias.Where(d => d.HoraInicio != null && d.HoraFin != null))
        {
            _db.Horarios.Add(new HorarioEstilista
            {
                EstilistaId = form.Id,
                DiaSemana = d.DiaSemana,
                HoraInicio = d.HoraInicio!.Value,
                HoraFin = d.HoraFin!.Value
            });
        }

        await _db.SaveChangesAsync();
        TempData["Mensaje"] = "Estilista actualizado correctamente";
        return RedirectToAction(nameof(Index));
    }

    // Activa o desactiva un estilista (no se borra)
    [HttpPost]
    public async Task<IActionResult> CambiarEstado(int id)
    {
        var estilista = await _db.Estilistas.FindAsync(id);
        if (estilista == null) return NotFound();

        estilista.Activo = !estilista.Activo;
        await _db.SaveChangesAsync();
        TempData["Mensaje"] = estilista.Activo ? "Estilista activado" : "Estilista desactivado";
        return RedirectToAction(nameof(Index));
    }
}