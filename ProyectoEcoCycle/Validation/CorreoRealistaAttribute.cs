using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ProyectoEcoCycle.Validation;

public class CorreoRealistaAttribute : ValidationAttribute
{
    private static readonly EmailAddressAttribute EmailAddressAttribute = new();

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var correo = value?.ToString()?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(correo))
        {
            return new ValidationResult("El correo electrónico es obligatorio.");
        }

        if (correo.Length < 6)
        {
            return new ValidationResult("El correo debe tener mínimo 6 caracteres.");
        }

        if (correo.Length > 100)
        {
            return new ValidationResult("El correo no debe superar los 100 caracteres.");
        }

        if (correo.Contains(' '))
        {
            return new ValidationResult("El correo no debe contener espacios.");
        }

        if (!EmailAddressAttribute.IsValid(correo))
        {
            return new ValidationResult("Escribe un correo con formato válido, por ejemplo usuario@dominio.com.");
        }

        var partes = correo.Split('@');
        if (partes.Length != 2 || string.IsNullOrWhiteSpace(partes[0]) || string.IsNullOrWhiteSpace(partes[1]))
        {
            return new ValidationResult("El correo debe contener un solo símbolo @.");
        }

        var dominio = partes[1];
        if (!dominio.Contains('.'))
        {
            return new ValidationResult("El dominio del correo debe tener una extensión, por ejemplo .com o .mx.");
        }

        var etiquetasDominio = dominio.Split('.', StringSplitOptions.RemoveEmptyEntries);
        if (etiquetasDominio.Length < 2)
        {
            return new ValidationResult("El dominio del correo no es válido.");
        }

        foreach (var etiqueta in etiquetasDominio)
        {
            if (etiqueta.Length == 0 || etiqueta.StartsWith('-') || etiqueta.EndsWith('-'))
            {
                return new ValidationResult("El dominio del correo no es válido.");
            }
        }

        var extension = etiquetasDominio[^1];
        if (!Regex.IsMatch(extension, "^[a-zA-Z]{2,24}$"))
        {
            return new ValidationResult("La extensión del correo debe tener entre 2 y 24 letras, por ejemplo .com, .mx, .edu o .org.");
        }

        return ValidationResult.Success;
    }
}
