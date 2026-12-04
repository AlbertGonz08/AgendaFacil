namespace AgendaFacil.Models;

public class Usuario
{
    public int Id { get; set; }
    public string NombreUsuario { get; set; } = "";
    public string ClaveHash { get; set; } = ""; // contraseña cifrada
    public string Rol { get; set; } = "Recepcionista"; // Administrador o Recepcionista
}