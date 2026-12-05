using System.ComponentModel.DataAnnotations;

namespace AgendaFacil.Models;

public class EstilistaForm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    public string Nombre { get; set; } = "";

    public bool Activo { get; set; } = true;

    public List<HorarioDia> Dias { get; set; } = new();
}

public class HorarioDia
{
    public int DiaSemana { get; set; }          // 0 = domingo 6 = sábado
    public string NombreDia { get; set; } = "";
    public TimeSpan? HoraInicio { get; set; }
    public TimeSpan? HoraFin { get; set; }
}