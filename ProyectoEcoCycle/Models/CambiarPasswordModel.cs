using System.ComponentModel.DataAnnotations;

namespace ProyectoEcoCycle.Models
{
    public class CambiarPasswordModel
    {
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "Ingrese la nueva contraseña.")]
        [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        public string NuevaPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme la contraseña.")]
        [Compare(nameof(NuevaPassword), ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmarPassword { get; set; } = string.Empty;
    }
}