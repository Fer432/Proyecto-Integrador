namespace ProyectoIntegrador.Services;

public class SesionService
{
    public int UsuarioId { get; private set; } = 0;
    public string NombreUsuario { get; private set; } = "";
    public bool HaySesion => UsuarioId > 0;

    public void IniciarSesion(int usuarioId, string nombre)
    {
        UsuarioId = usuarioId;
        NombreUsuario = nombre;
    }

    public void CerrarSesion()
    {
        UsuarioId = 0;
        NombreUsuario = "";
    }
}