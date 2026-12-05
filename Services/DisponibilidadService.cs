using AgendaFacil.Data;
using AgendaFacil.Models;
using Microsoft.EntityFrameworkCore;

namespace AgendaFacil.Services;

public class DisponibilidadService
{
    private readonly AppDbContext _db;

    
    public const int PasoMinutos = 30;

    public DisponibilidadService(AppDbContext db)
    {
        _db = db;
    }

    // Devuelve las horas de inicio libres de un estilista en una fecha
    public async Task<List<DateTime>> ObtenerHorariosLibres(Servicio servicio, int estilistaId, DateTime fecha)
    {
        var libres = new List<DateTime>();
        var dia = (int)fecha.DayOfWeek; // 0 = domingo 6 = sábado

        var horario = await _db.Horarios
            .FirstOrDefaultAsync(h => h.EstilistaId == estilistaId && h.DiaSemana == dia);
        if (horario == null) return libres; // no trabaja ese día

        var desde = fecha.Date;
        var hasta = desde.AddDays(1);

        // Solo las citas programadas ocupan horario 
        var citas = await _db.Citas
            .Where(c => c.EstilistaId == estilistaId
                        && c.Estado == "Programada"
                        && c.Inicio >= desde && c.Inicio < hasta)
            .ToListAsync();

        var duracion = TimeSpan.FromMinutes(servicio.DuracionMinutos);
        var actual = desde + horario.HoraInicio;
        var limite = desde + horario.HoraFin;
        var ahora = DateTime.Now;

        while (actual + duracion <= limite)
        {
            var fin = actual + duracion;
            var ocupado = citas.Any(c => actual < c.Fin && fin > c.Inicio); 
            if (!ocupado && actual > ahora)
            {
                libres.Add(actual);
            }
            actual = actual.AddMinutes(PasoMinutos);
        }

        return libres;
    }
}