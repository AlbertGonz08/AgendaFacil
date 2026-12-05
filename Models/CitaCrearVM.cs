using System.ComponentModel.DataAnnotations;

namespace AgendaFacil.Models;

public class CitaCrearVM
{
    public int ServicioId { get; set; }
    public int EstilistaId { get; set; }
    public DateTime Inicio { get; set; }

    [Required(ErrorMessage = "Seleccione un cliente")]
    public int? ClienteId { get; set; }

    public Servicio? Servicio { get; set; }
    public Estilista? Estilista { get; set; }
    public List<Cliente> Clientes { get; set; } = new();
}