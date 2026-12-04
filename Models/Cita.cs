namespace AgendaFacil.Models;

public class Cita
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public int ServicioId { get; set; }
    public Servicio? Servicio { get; set; }
    public int EstilistaId { get; set; }
    public Estilista? Estilista { get; set; }
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
    public string Estado { get; set; } = "Programada"; // Programada o Cancelada
}