using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Services;

public class AuthSessionService
{
    public Usuario? UsuarioActual { get; private set; }
    public bool EstaAutenticado => UsuarioActual is not null;

    public void IniciarSesion(Usuario usuario)
    {
        UsuarioActual = usuario;
    }

    public void CerrarSesion()
    {
        UsuarioActual = null;
    }
}
