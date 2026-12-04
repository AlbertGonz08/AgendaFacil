using System.ComponentModel.DataAnnotations;

namespace AgendaFacil.Models;

public class Servicio
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    public string Nombre { get; set; } = "";

    [Range(5, 480, ErrorMessage = "La duración debe estar entre 5 y 480 minutos")]
    public int DuracionMinutos { get; set; }

    [Range(0.01, 1000000, ErrorMessage = "El precio debe ser mayor que 0")]
    public decimal Precio { get; set; }

    public bool Activo { get; set; } = true; // se desactiva en vez de borrar
}