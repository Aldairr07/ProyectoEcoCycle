using ProyectoEcoCycle.Shared.Domain;

namespace ProyectoEcoCycle.Models;

public class AuthResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public Usuario? Usuario { get; set; }

    public static AuthResult Ok(Usuario usuario, string message = "Operación correcta")
    {
        return new AuthResult
        {
            Success = true,
            Message = message,
            Usuario = usuario
        };
    }

    public static AuthResult Fail(string message)
    {
        return new AuthResult
        {
            Success = false,
            Message = message
        };
    }
}
