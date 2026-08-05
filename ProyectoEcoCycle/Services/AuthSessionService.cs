using ProyectoEcoCycle.Components.Pages;
using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Services;

public class AuthSessionService
{
    public Usuario? UsuarioActual { get; private set; }

    public bool EstaAutenticado => UsuarioActual is not null;

    public string RolActual => UsuarioRoles.Normalizar(UsuarioActual?.Rol);

    public bool EsAdministrador => RolActual == UsuarioRoles.Administrador;

    public bool EsRecolector => RolActual == UsuarioRoles.Recolector;

    public event Action? OnChange;

    public void IniciarSesion(Usuario usuario)
    {
        usuario.Rol = UsuarioRoles.Normalizar(usuario.Rol);
        UsuarioActual = usuario;
        NotificarCambio();
    }

    public void ActualizarUsuarioActual(Usuario usuario)
    {
        if (UsuarioActual?.IdUsuario != usuario.IdUsuario)
        {
            return;
        }

        usuario.Rol = UsuarioRoles.Normalizar(usuario.Rol);
        UsuarioActual = usuario;
        NotificarCambio();
    }

    public void CerrarSesion()
    {
        
        UsuarioActual = null;
        NotificarCambio();
       
    }

    public bool TieneRol(params string[] roles)
    {
        if (!EstaAutenticado)
        {
            return false;
        }

        return roles.Any(rol => UsuarioRoles.Normalizar(rol) == RolActual);
    }

    private void NotificarCambio()
    {
        OnChange?.Invoke();
    }
}
