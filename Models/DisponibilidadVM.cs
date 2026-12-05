namespace AgendaFacil.Models;

public class DisponibilidadVM
{
    public int? ServicioId { get; set; }
    public int? EstilistaId { get; set; }
    public DateTime? Fecha { get; set; }

    public List<Servicio> Servicios { get; set; } = new();
    public List<Estilista> Estilistas { get; set; } = new();

    public List<DateTime> Horarios { get; set; } = new();
    public bool Consultado { get; set; }
    public string? Error { get; set; }
}