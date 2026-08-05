using System.ComponentModel.DataAnnotations;
using ProyectoEcoCycle.Validation;

namespace ProyectoEcoCycle.Models;

public class LoginModel
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [CorreoRealista]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    public string Contrasena { get; set; } = string.Empty;
}
