using System.ComponentModel.DataAnnotations;

namespace AgendaFacil.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "El teléfono es obligatorio")]
    public string Telefono { get; set; } = "";

    [EmailAddress(ErrorMessage = "Correo no válido")]
    public string? Correo { get; set; }
}