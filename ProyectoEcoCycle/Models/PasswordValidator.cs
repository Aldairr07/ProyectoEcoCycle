namespace ProyectoEcoCycle.Models
{
    public static class PasswordValidator
    {
        public static bool EsValida(string password, out string mensaje)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                mensaje = "La contraseña es obligatoria.";
                return false;
            }

            if (password.Length < 8)
            {
                mensaje = "La contraseña debe tener al menos 8 caracteres.";
                return false;
            }

            if (!password.Any(char.IsUpper))
            {
                mensaje = "La contraseña debe contener al menos una letra mayúscula.";
                return false;
            }

            if (!password.Any(char.IsLower))
            {
                mensaje = "La contraseña debe contener al menos una letra minúscula.";
                return false;
            }

            if (!password.Any(char.IsDigit))
            {
                mensaje = "La contraseña debe contener al menos un número.";
                return false;
            }

            mensaje = "";
            return true;
        }
    }
}
