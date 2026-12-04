using System.ComponentModel.DataAnnotations;

namespace AgendaFacil.Models;

public class Estilista
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    public string Nombre { get; set; } = "";

    public bool Activo { get; set; } = true;

    public List<HorarioEstilista> Horarios { get; set; } = new();
}

public class HorarioEstilista
{
    public int Id { get; set; }
    public int EstilistaId { get; set; }
    public int DiaSemana { get; set; }      // 0 = domingo 6 = sábado
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
}