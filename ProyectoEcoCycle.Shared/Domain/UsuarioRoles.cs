using System;
using System.Linq;

namespace ProyectoEcoCycle.Shared.Domain;

public static class UsuarioRoles
{
    public const string Usuario = "Usuario";
    public const string Recolector = "Recolector";
    public const string Administrador = "Administrador";

    public static readonly string[] Todos =
    {
        Usuario,
        Recolector,
        Administrador
    };

    public static bool EsValido(string? rol)
    {
        if (string.IsNullOrWhiteSpace(rol))
        {
            return false;
        }

        return Todos.Any(r => string.Equals(r, rol.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public static string Normalizar(string? rol)
    {
        if (string.IsNullOrWhiteSpace(rol))
        {
            return Usuario;
        }

        var rolEncontrado = Todos.FirstOrDefault(r => string.Equals(r, rol.Trim(), StringComparison.OrdinalIgnoreCase));
        return rolEncontrado ?? Usuario;
    }
}
