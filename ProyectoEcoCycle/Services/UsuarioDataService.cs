using Microsoft.EntityFrameworkCore;
using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Contracts.Services;
using ProyectoEcoCycle.Models;
using ProyectoEcoCycle.Shared.Domain;
using System.ComponentModel.DataAnnotations;

public class UsuarioDataService : IUsuarioDataService
{
    private readonly IUsuarioRepository _repository;
    private readonly ProyectoEcoCycle.Services.PasswordService _passwordService;

    public UsuarioDataService(IUsuarioRepository repository, ProyectoEcoCycle.Services.PasswordService passwordService)
    {
        _repository = repository;
        _passwordService = passwordService;
    }

    public Task<Usuario> AddUsuarioAsync(Usuario usuario)
    {
        usuario.Rol = UsuarioRoles.Normalizar(usuario.Rol);
        return _repository.AddUsuarioAsync(usuario);
    }

    public Task DeleteUsuarioAsync(int usuarioId)
    {
        return _repository.DeleteUsuarioAsync(usuarioId);
    }

    public async Task<IEnumerable<Usuario>> GetAllUsuarioAsync()
    {
        var usuarios = await _repository.GetAllUsuarioAsync();

        foreach (var usuario in usuarios)
        {
            usuario.Rol = UsuarioRoles.Normalizar(usuario.Rol);
        }

        return usuarios;
    }

    public async Task<Usuario?> GetUsuarioByIdAsync(int usuarioId)
    {
        var usuario = await _repository.GetUsuarioByIdAsync(usuarioId);

        if (usuario is not null)
        {
            usuario.Rol = UsuarioRoles.Normalizar(usuario.Rol);
        }

        return usuario;
    }

    public async Task<Usuario?> GetUsuarioByCorreoAsync(string correo)
    {
        var usuario = await _repository.GetUsuarioByCorreoAsync(correo);

        if (usuario is not null)
        {
            usuario.Rol = UsuarioRoles.Normalizar(usuario.Rol);
        }

        return usuario;
    }

    public async Task<bool> CorreoExisteAsync(string correo)
    {
        return await _repository.CorreoExisteAsync(correo);
    }

    public Task<Usuario> UpdateUsuarioAsync(Usuario usuario)
    {
        usuario.Rol = UsuarioRoles.Normalizar(usuario.Rol);
        return _repository.UpdateUsuarioAsync(usuario);
    }

    public async Task<AuthResult> RegistrarUsuarioAsync(RegisterModel model)
    {
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(model);

        if (!Validator.TryValidateObject(model, validationContext, validationResults, validateAllProperties: true))
        {
            return AuthResult.Fail(validationResults.First().ErrorMessage ?? "Revisa los datos del formulario.");
        }

        var correoNormalizado = model.Correo.Trim().ToLower();

        if (await _repository.CorreoExisteAsync(correoNormalizado))
        {
            return AuthResult.Fail("Ya existe una cuenta registrada con ese correo electrónico.");
        }

        var usuariosActuales = (await _repository.GetAllUsuarioAsync()).ToList();
        var existeAdministrador = usuariosActuales.Any(u => UsuarioRoles.Normalizar(u.Rol) == UsuarioRoles.Administrador);

        var usuario = new Usuario
        {
            Nombre = model.Nombre.Trim(),
            Correo = correoNormalizado,
            Contrasena = _passwordService.HashPassword(model.Contrasena),
            Puntos = 0,
            Rol = existeAdministrador ? UsuarioRoles.Usuario : UsuarioRoles.Administrador
        };

        try
        {
            var usuarioGuardado = await _repository.AddUsuarioAsync(usuario);
            return AuthResult.Ok(usuarioGuardado, "Usuario registrado correctamente.");
        }
        catch (DbUpdateException)
        {
            return AuthResult.Fail("No se pudo registrar. Es posible que el correo ya exista.");
        }
    }

    public async Task<AuthResult> IniciarSesionAsync(LoginModel model)
    {
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(model);

        if (!Validator.TryValidateObject(model, validationContext, validationResults, validateAllProperties: true))
        {
            return AuthResult.Fail(validationResults.First().ErrorMessage ?? "Revisa los datos del formulario.");
        }

        var usuario = await _repository.GetUsuarioByCorreoAsync(model.Correo);

        if (usuario is null)
        {
            return AuthResult.Fail("El correo o la contraseña son incorrectos.");
        }

        var passwordCorrecta = _passwordService.VerifyPassword(model.Contrasena, usuario.Contrasena);

        if (!passwordCorrecta)
        {
            return AuthResult.Fail("El correo o la contraseña son incorrectos.");
        }

        usuario.Rol = UsuarioRoles.Normalizar(usuario.Rol);
        return AuthResult.Ok(usuario, "Inicio de sesión correcto.");
    }

    public async Task<AuthResult> CambiarRolAsync(int usuarioId, string nuevoRol)
    {
        if (!UsuarioRoles.EsValido(nuevoRol))
        {
            return AuthResult.Fail("El rol seleccionado no es válido.");
        }

        var rolNormalizado = UsuarioRoles.Normalizar(nuevoRol);

        var usuario = await _repository.GetUsuarioByIdAsync(usuarioId);

        if (usuario is null)
        {
            return AuthResult.Fail("No se encontró el usuario seleccionado.");
        }

        usuario.Rol = rolNormalizado;
        var usuarioActualizado = await _repository.UpdateUsuarioAsync(usuario);

        return AuthResult.Ok(usuarioActualizado, $"El rol de {usuarioActualizado.Nombre} fue actualizado a {rolNormalizado}.");
    }
}
