namespace ProyectoIntegrador.Models;

public class Partido
{
    public int Id { get; set; }
    public string Local { get; set; } = "";
    public string Visitante { get; set; } = "";
    public string Sede { get; set; } = "";
    public DateTime Fecha { get; set; }
    public string Estado { get; set; } = "";
}